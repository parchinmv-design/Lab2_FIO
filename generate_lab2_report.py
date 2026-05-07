from pathlib import Path
from docx import Document
from docx.shared import Pt

ROOT = Path(__file__).resolve().parent


def read_text(path: Path) -> str:
    for encoding in ("utf-8", "utf-16", "cp1251"):
        try:
            return path.read_text(encoding=encoding)
        except UnicodeDecodeError:
            continue
    return path.read_text(errors="replace")


def setup(document: Document) -> None:
    style = document.styles["Normal"]
    style.font.name = "Times New Roman"
    style.font.size = Pt(12)


def add_table(document: Document, headers, rows) -> None:
    table = document.add_table(rows=1, cols=len(headers))
    table.style = "Table Grid"
    for index, header in enumerate(headers):
        table.rows[0].cells[index].text = str(header)
    for row in rows:
        cells = table.add_row().cells
        for index, value in enumerate(row):
            cells[index].text = str(value)


def add_numbered(document: Document, items) -> None:
    for item in items:
        document.add_paragraph(item, style="List Number")


document = Document()
setup(document)

document.add_heading("Отчет по лабораторной работе №2", 0)
document.add_paragraph("Тема: Юнит-тестирование проектов.")
document.add_paragraph("Средства: C#, .NET 8, xUnit.")

document.add_heading("Цель работы", level=1)
document.add_paragraph(
    "Реализовать юнит-тесты для метода проверки регистрационных данных из собственного проекта "
    "лабораторной работы №1 и для метода из другого проекта. Проверить соответствие требованиям, "
    "зафиксировать статистику прохождения и локализовать дефекты внешней реализации."
)

document.add_heading("Тестируемые проекты", level=1)
add_table(document, ["Проект", "Описание", "Тестовый проект"], [
    ("OwnRegistration", "Собственная реализация валидатора регистрации из Lab1", "OwnRegistration.Tests"),
    ("ExternalRegistration", "Внешняя реализация валидатора регистрации с выявленными дефектами", "ExternalRegistration.Tests"),
])

document.add_heading("Группы проверок", level=1)
add_numbered(document, [
    "Успешная регистрация: строковый логин, телефон, email.",
    "Проверка логина: пустое значение, пробелы, занятые значения, формат телефона, формат email, строковый логин.",
    "Проверка пароля: длина, пробелы, запрещенные символы, верхний и нижний регистр, цифра, спецсимвол.",
    "Проверка подтверждения пароля: пустое подтверждение и несовпадение значений.",
    "Проверка маскирования паролей в собственной реализации: одинаковые и разные входные значения."
])

document.add_heading("Статистика прохождения", level=1)
add_table(document, ["Проект", "Всего тестов", "Пройдено", "Не пройдено", "Вывод"], [
    ("OwnRegistration", 35, 35, 0, "Все требования подтверждены тестами."),
    ("ExternalRegistration", 38, 21, 17, "Найдены дефекты реализации требований Lab1."),
])

document.add_heading("Не проходящие тесты внешнего проекта", level=1)
failed_rows = [
    ("1", "PlainLoginWithForbiddenCharacters: юзер123", "Строковый логин с кириллицей принят как корректный."),
    ("2", "PlainLoginWithForbiddenCharacters: name!", "Строковый логин со спецсимволом принят как корректный."),
    ("3", "PlainLoginWithForbiddenCharacters: user-name", "Строковый логин с дефисом принят как корректный."),
    ("4", "InvalidPhone: 7-913-555-4433", "Телефон без плюса принят как корректный строковый логин."),
    ("5", "InvalidEmail: @example.com", "Email без локальной части принят как корректный."),
    ("6", "InvalidEmail: student@example.", "Email без доменной зоны принят как корректный."),
    ("7", "ReservedLogin: manager", "Занятый логин отсутствует в списке."),
    ("8", "ReservedLogin: support", "Занятый логин отсутствует в списке."),
    ("9", "ReservedLogin: test_user", "Занятый логин отсутствует в списке."),
    ("10", "ReservedLogin: ivan_2024", "Занятый логин отсутствует в списке."),
    ("11", "ReservedLogin: +7-999-111-2233", "Занятый телефон отсутствует в списке."),
    ("12", "ReservedLogin: demo@example.com", "Занятый email отсутствует в списке."),
    ("13", "PasswordWithForbiddenCharacters: Password1!", "Пароль с латиницей принят как корректный."),
    ("14", "PasswordWithForbiddenCharacters: ПарольA1!", "Пароль со смешением кириллицы и латиницы принят."),
    ("15", "PasswordWithoutSpecialCharacter", "Пароль без спецсимвола принят как корректный."),
    ("16", "PasswordWithSpace", "Пароль с пробелом принят как корректный."),
    ("17", "LoginWithSpace", "Логин с пробелом принят как корректный."),
]
add_table(document, ["№", "Тест", "Причина падения"], failed_rows)

document.add_heading("Локализация проблем внешнего проекта", level=1)
add_table(document, ["Строки", "Участок", "Проблема", "Предложение по исправлению"], [
    ("9-14", "ReservedLogins", "Список занятых логинов содержит только admin, root, user.", "Добавить полный предустановленный список из требований Lab1."),
    ("23-26", "Проверка телефона", "Телефон проверяется только если строка начинается с '+'. Значения телефонного вида без плюса могут уйти в строковый логин.", "Явно валидировать телефонный шаблон и отклонять строки с телефонными разделителями."),
    ("28-31", "Проверка email", "Проверяется только наличие точки, нет полноценного шаблона xxx@xxx.xxx.", "Использовать регулярное выражение для email."),
    ("33-36", "Проверка строкового логина", "Проверяется только длина, нет запрета кириллицы, дефиса, спецсимволов и пробелов.", "Добавить Regex ^[A-Za-z0-9_]+$ и проверку пробелов."),
    ("38-56", "Проверка пароля", "Нет проверки на кириллицу, спецсимвол и пробельные символы. char.IsUpper/IsLower пропускает латиницу.", "Проверять разрешенные символы через кириллический regex и отдельно требовать спецсимвол."),
    ("58-61", "Подтверждение", "Несовпадение проверяется, но пустое подтверждение отдельно не диагностируется.", "Добавить отдельную проверку пустого confirmation."),
])

document.add_heading("Протокол запуска OwnRegistration.Tests", level=1)
document.add_paragraph(read_text(ROOT / "own-test-results.txt")[:3000])

document.add_heading("Протокол запуска ExternalRegistration.Tests", level=1)
document.add_paragraph(read_text(ROOT / "external-test-results.txt")[:5000])

document.add_heading("Вывод", level=1)
document.add_paragraph(
    "Для собственного проекта реализовано 35 unit-тестов, все тесты проходят. Для внешнего проекта "
    "реализовано 38 unit-тестов, из них 17 не проходят. Основные причины дефектов: неполный список "
    "занятых логинов, слабая проверка email, отсутствие проверки символов строкового логина, отсутствие "
    "ограничения пароля только кириллицей и отсутствие требования спецсимвола."
)

document.save(ROOT / "Lab2_UnitTesting_Report.docx")
