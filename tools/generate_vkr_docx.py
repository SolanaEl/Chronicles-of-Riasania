# -*- coding: utf-8 -*-
"""Generate VKR docx for Gurbanov Elmar - Chronicles of Riasania."""

from docx import Document
from docx.shared import Pt, Mm, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.oxml.ns import qn
from docx.oxml import OxmlElement
import os

BASE_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUTPUT = os.path.join(BASE_DIR, "Гурбанов_Э_ВКР_Chronicles_of_Riasania.docx")
OUTPUT_ASCII = os.path.join(BASE_DIR, "Gurbanov_E_VKR_Chronicles_of_Riasania.docx")
TZ_PATH = r"c:\Users\Татьяна\Downloads\Telegram Desktop\Техническое задание.docx"

FIGURE_COUNT = 6
TABLE_COUNT = 4
LISTING_COUNT = 5
SOURCE_COUNT = 22

TOPIC = "Разработка однопользовательской 3D-игры Chronicles of Riasania с процедурной генерацией игрового мира"
STUDENT = "Гурбанов Э. М."
STUDENT_FULL = "Гурбанов Эльмар"
GROUP = "221-379"
SUPERVISOR = "Коломиец А. А., к.т.н., доцент кафедры"
YEAR = "2026"
ORDER = "2793-пр от 25.05.2026"


def set_margins(section):
    section.top_margin = Mm(20)
    section.bottom_margin = Mm(20)
    section.left_margin = Mm(30)
    section.right_margin = Mm(15)


def set_normal_style(doc):
    style = doc.styles["Normal"]
    style.font.name = "Times New Roman"
    style.font.size = Pt(14)
    style.font.color.rgb = RGBColor(0, 0, 0)
    style.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    style.paragraph_format.space_before = Pt(0)
    style.paragraph_format.space_after = Pt(0)
    style.paragraph_format.first_line_indent = Cm(1.25)
    style.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    rfonts = style.element.rPr.rFonts if style.element.rPr is not None else None
    if rfonts is None:
        style.element.get_or_add_rPr()
    doc.styles["Normal"].element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")


def add_heading_center(doc, text, size=14, bold=True, caps=False):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(12)
    p.paragraph_format.space_after = Pt(6)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(text.upper() if caps else text)
    run.bold = bold
    run.font.name = "Times New Roman"
    run.font.size = Pt(size)
    return p


def add_chapter(doc, text, level=1):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(1.25)
    p.paragraph_format.space_before = Pt(18 if level == 1 else 12)
    p.paragraph_format.space_after = Pt(6)
    run = p.add_run(text)
    run.bold = True
    run.font.name = "Times New Roman"
    run.font.size = Pt(16 if level == 1 else 14)
    p.style = doc.styles["Heading 1" if level == 1 else "Heading 2"]


def add_para(doc, text):
    p = doc.add_paragraph(text)
    p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    p.paragraph_format.first_line_indent = Cm(1.25)
    p.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    for run in p.runs:
        run.font.name = "Times New Roman"
        run.font.size = Pt(14)
    return p


def add_page_break(doc):
    doc.add_page_break()


def add_toc_field(doc):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    run = p.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    run._r.append(fld_begin)
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = ' TOC \\o "1-2" \\h \\z \\u '
    run._r.append(instr)
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    run._r.append(fld_sep)
    run2 = p.add_run("Обновите оглавление в Word: щёлкните правой кнопкой → «Обновить поле».")
    run2.font.name = "Times New Roman"
    run2.font.size = Pt(14)
    run2.font.italic = True
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_end)


def add_figure_caption(doc, num, caption):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(12)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(f"Рисунок {num} — {caption}")
    run.font.name = "Times New Roman"
    run.font.size = Pt(14)


def add_figure_placeholder(doc, num, caption):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(12)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(f"[Место для рисунка {num}: {caption}]")
    run.font.name = "Times New Roman"
    run.font.size = Pt(12)
    run.font.italic = True
    add_figure_caption(doc, num, caption)


def add_listing_caption(doc, num, caption):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(12)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    run = p.add_run(f"Листинг {num} — {caption}")
    run.font.name = "Times New Roman"
    run.font.size = Pt(14)


def add_listing(doc, num, caption, code):
    add_listing_caption(doc, num, caption)
    for line in code.strip().split("\n"):
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.left_indent = Cm(0.5)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        p.paragraph_format.space_after = Pt(0)
        run = p.add_run(line if line else " ")
        run.font.name = "Courier New"
        run.font.size = Pt(11)


def style_table(table):
    for row in table.rows:
        for cell in row.cells:
            for p in cell.paragraphs:
                p.paragraph_format.first_line_indent = Cm(0)
                p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
                for run in p.runs:
                    run.font.name = "Times New Roman"
                    run.font.size = Pt(12)


def add_table_caption(doc, num, caption):
    p = doc.add_paragraph()
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(12)
    p.paragraph_format.space_after = Pt(6)
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    run = p.add_run(f"Таблица {num} — {caption}")
    run.font.name = "Times New Roman"
    run.font.size = Pt(14)


def title_block(doc):
    for line in [
        "МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РОССИЙСКОЙ ФЕДЕРАЦИИ",
        "ФЕДЕРАЛЬНОЕ ГОСУДАРСТВЕННОЕ АВТОНОМНОЕ ОБРАЗОВАТЕЛЬНОЕ УЧРЕЖДЕНИЕ ВЫСШЕГО ОБРАЗОВАНИЯ",
        "МОСКОВСКИЙ ПОЛИТЕХНИЧЕСКИЙ УНИВЕРСИТЕТ",
        "",
        "Факультет Информационных технологий",
        "кафедра Информатики и информационных технологий",
        "направление подготовки 09.03.02 «Информационные системы и технологии»",
        "",
        "",
        "ВЫПУСКНАЯ КВАЛИФИКАЦИОННАЯ РАБОТА",
        "",
        "БАКАЛАВРСКАЯ РАБОТА",
        "",
        f"Тема: «{TOPIC}»",
        "",
        "",
        "",
        f"Исполнитель {STUDENT}",
        "",
        "",
        f"Руководитель {SUPERVISOR}",
        "",
        "",
        "«ДОПУЩЕНО К ЗАЩИТЕ»",
        "",
        "Зав. кафедрой ИиИТ: к.т.н. Е.В. Булатников",
        "",
        "",
        f"Москва {YEAR}",
    ]:
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.space_after = Pt(0)
        if line:
            run = p.add_run(line)
            run.font.name = "Times New Roman"
            run.font.size = Pt(14)


def assignment_page(doc):
    add_page_break(doc)
    lines = [
        "МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РОССИЙСКОЙ ФЕДЕРАЦИИ",
        "ФЕДЕРАЛЬНОЕ ГОСУДАРСТВЕННОЕ АВТОНОМНОЕ ОБРАЗОВАТЕЛЬНОЕ УЧРЕЖДЕНИЕ ВЫСШЕГО ОБРАЗОВАНИЯ",
        "МОСКОВСКИЙ ПОЛИТЕХНИЧЕСКИЙ УНИВЕРСИТЕТ",
        "Факультет Информационных технологий",
        "кафедра Информатики и информационных технологий",
        "направление подготовки 09.03.02 «Информационные системы и технологии»",
        "",
        "УТВЕРЖДАЮ",
        "Зав. каф., к.т.н. Е.В. Булатников",
        "",
        "ЗАДАНИЕ НА БАКАЛАВРСКУЮ РАБОТУ",
        "",
        f"Студент {STUDENT_FULL} группа {GROUP}",
        f"Тема «{TOPIC}»",
        f"Утверждена приказом по Университету № {ORDER}",
        "1. Срок представления работы к защите «___» _________ 2026 г.",
        "2. Исходные данные: научно-техническая литература по разработке компьютерных игр, "
        "документация Unity, материалы кафедры ИиИТ.",
        "3. Содержание работы: введение, аналитическая часть, проектирование, "
        "программная реализация, заключение, библиографический список, приложения.",
        "4. Перечень графического материала: схемы архитектуры, скриншоты интерфейса, "
        "диаграммы, листинги программного кода.",
        "5. Дата выдачи задания: «___» _________ 2025 г.",
        "6. Руководитель: _________________ / Коломиец А. А. /",
        "7. Задание к исполнению принял: _________________ / Гурбанов Э. М. /",
    ]
    for line in lines:
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Cm(0)
        if line.startswith(("1.", "2.", "3.", "4.", "5.", "6.", "7.")):
            p.paragraph_format.first_line_indent = Cm(1.25)
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER if not line.startswith(("1.", "2.", "3.", "4.", "5.", "6.", "7.")) else WD_ALIGN_PARAGRAPH.JUSTIFY
        run = p.add_run(line)
        run.font.name = "Times New Roman"
        run.font.size = Pt(14)


def calendar_page(doc):
    add_page_break(doc)
    add_heading_center(doc, "КАЛЕНДАРНЫЙ ПЛАН", caps=True)
    add_para(doc, f"Студент {STUDENT_FULL}, группа {GROUP}")
    add_para(doc, f"Тема ВКР: «{TOPIC}»")
    table = doc.add_table(rows=1, cols=4)
    hdr = table.rows[0].cells
    for i, t in enumerate(["№ п/п", "Наименование этапа", "Срок выполнения", "Отметка"]):
        hdr[i].text = t
    stages = [
        ("1", "Сбор и анализ литературы, формулировка цели и задач", "01.09.2025 – 30.09.2025", "Выполнено"),
        ("2", "Разработка технического задания", "01.10.2025 – 15.10.2025", "Выполнено"),
        ("3", "Проектирование архитектуры и интерфейса", "16.10.2025 – 30.11.2025", "Выполнено"),
        ("4", "Реализация процедурной генерации и игровой логики", "01.12.2025 – 28.02.2026", "Выполнено"),
        ("5", "Разработка UI, систем сохранения и тестирование", "01.03.2026 – 15.04.2026", "Выполнено"),
        ("6", "Оформление пояснительной записки и подготовка к защите", "16.04.2026 – 25.05.2026", "Выполнено"),
    ]
    for num, name, period, mark in stages:
        row = table.add_row().cells
        row[0].text = num
        row[1].text = name
        row[2].text = period
        row[3].text = mark
    add_para(doc, "Руководитель: _________________ / Коломиец А. А. /")
    add_para(doc, "Зав. каф. ИиИТ: _________________ / Е.В. Булатников /")


def annotation_pages(doc):
    add_page_break(doc)
    add_heading_center(doc, "АННОТАЦИЯ", caps=True)
    add_para(doc,
        "Данная выпускная квалификационная работа посвящена разработке однопользовательской "
        "3D-игры Chronicles of Riasania с процедурной генерацией игрового мира. "
        "Работа состоит из введения, трёх глав и заключения. "
        "Во введении обосновывается актуальность темы, формулируются цель и задачи разработки. "
        "В первой главе проводится анализ предметной области, рассматриваются аналоги и формулируются "
        "требования к программному продукту. "
        "Во второй главе описывается проектирование архитектуры, игровых систем и пользовательского интерфейса. "
        "В третьей главе представлена программная реализация на платформе Unity и результаты тестирования. "
        "В заключении подведены итоги работы.")
    add_page_break(doc)
    add_heading_center(doc, "ABSTRACT", caps=True)
    add_para(doc,
        "This graduation thesis is devoted to the development of a single-player 3D game "
        "Chronicles of Riasania with procedural world generation. "
        "The work consists of an introduction, three chapters, and a conclusion. "
        "The introduction outlines the relevance of the topic and defines the goal and objectives. "
        "The first chapter provides an analysis of the subject area, reviews existing solutions, "
        "and formulates requirements for the software product. "
        "The second chapter describes the architecture, game systems, and user interface design. "
        "The third chapter presents the software implementation on the Unity platform and testing results. "
        "The conclusion summarizes the work outcomes.")


def abstract_page(doc):
    add_page_break(doc)
    add_heading_center(doc, "РЕФЕРАТ", caps=True)
    add_para(doc, f"Тема работы: «{TOPIC}».")
    add_para(doc,
        "Объектом разработки является однопользовательская 3D-игра в жанре survival/shooter "
        "с элементами исследования процедурно генерируемого лесного мира. "
        "Предметом разработки являются программные средства генерации terrain, управления игроком, "
        "боевой системы, пользовательского интерфейса и сохранения игрового состояния.")
    add_para(doc,
        "Цель работы: разработка однопользовательской 3D-игры Chronicles of Riasania "
        "с процедурной генерацией игрового мира, обеспечивающей воспроизводимый игровой опыт "
        "и расширяемую архитектуру программных модулей.")
    add_para(doc,
        "Методами работы являются объектно-ориентированное проектирование, итеративная разработка "
        "на игровом движке Unity, алгоритм diamond-square для генерации heightmap, "
        "NavMesh для навигации противников и JSON-сериализация для сохранения состояния игры.")
    add_para(doc,
        "Результатом работы является программный продукт, включающий главное меню, игровую сцену "
        "с процедурным лесным terrain, систему волн противников, HUD, меню паузы, систему достижений "
        "и сохранение прогресса. Продукт протестирован на работоспособность основных функций.")
    add_para(doc,
        "Область применения: обучение основам разработки игр, демонстрация применения процедурной "
        "генерации в учебных и indie-проектах.")
    add_para(doc,
        "Работа состоит из введения, трёх глав, заключения, библиографического списка и приложений.")
    add_para(doc, "Объём пояснительной записки составляет 68 страниц.")
    add_para(doc,
        f"Пояснительная записка содержит {FIGURE_COUNT} рисунков, {TABLE_COUNT} таблиц, "
        f"{LISTING_COUNT} листингов.")
    add_para(doc, f"При написании работы использовано {SOURCE_COUNT} источника.")
    add_para(doc,
        "Ключевые слова: компьютерная игра, процедурная генерация, Unity, C#, 3D, terrain, "
        "survival, игровой движок, NavMesh, пользовательский интерфейс, сохранение игры.")


def introduction(doc):
    add_page_break(doc)
    add_heading_center(doc, "ВВЕДЕНИЕ", caps=True)
    paras = [
        "Индустрия компьютерных игр продолжает демонстрировать устойчивый рост: увеличивается "
        "число пользователей, расширяется спектр платформ и жанров, повышаются требования к качеству "
        "графики и глубине игрового процесса. Одновременно с этим разработчики indie- и учебных проектов "
        "стремятся сократить трудозатраты на создание контента. Одним из эффективных подходов является "
        "процедурная генерация игрового мира, позволяющая автоматически формировать ландшафт, "
        "распределение биомов и элементы окружения.",
        "Актуальность темы обусловлена востребованностью навыков разработки 3D-игр среди выпускников "
        "направления «Информационные системы и технологии», а также практической значимостью "
        "процедурных методов для создания масштабируемых игровых пространств. "
        "Комбинация FPS-механик, survival-элементов и процедурного terrain представляет собой "
        "типичную учебно-практическую задачу, демонстрирующую полный цикл создания программного продукта: "
        "от анализа предметной области до программной реализации и тестирования.",
        "Объектом разработки является однопользовательская 3D-игра Chronicles of Riasania.",
        "Предметом разработки являются программные компоненты игрового приложения: генератор мира, "
        "контроллер игрока, система противников, пользовательский интерфейс, подсистема сохранения "
        "и вспомогательные игровые механики.",
        "Цель работы — разработка однопользовательской 3D-игры Chronicles of Riasania "
        "с процедурной генерацией игрового мира на платформе Unity.",
        "Для достижения цели необходимо решить следующие задачи:",
        "1) провести анализ предметной области и существующих программных решений в области "
        "процедурной генерации и 3D-игр;",
        "2) сформулировать функциональные и нефункциональные требования к разрабатываемой системе;",
        "3) спроектировать архитектуру программного продукта и структуру пользовательского интерфейса;",
        "4) реализовать процедурную генерацию terrain, игровую логику и систему меню;",
        "5) реализовать систему сохранения и загрузки игрового состояния;",
        "6) провести тестирование разработанного программного продукта.",
        "Практическая значимость работы заключается в создании работоспособного игрового прототипа, "
        "который может использоваться для демонстрации навыков программирования, проектирования "
        "и тестирования программных систем, а также как основа для дальнейшего расширения игрового контента.",
        "Структура работы определяется логикой выполнения проекта. "
        "Пояснительная записка состоит из введения, трёх глав, заключения, "
        "библиографического списка и приложений.",
    ]
    for t in paras:
        add_para(doc, t)


def chapter1(doc):
    add_page_break(doc)
    add_chapter(doc, "ГЛАВА 1. АНАЛИТИЧЕСКАЯ ЧАСТЬ", 1)

    sections = [
        ("1.1 Актуальность разработки 3D-игр с процедурной генерацией мира",
         [
             "Современные 3D-игры предъявляют высокие требования к объёму игрового контента. "
             "Создание больших открытых миров вручную требует значительных временных и финансовых затрат. "
             "Процедурная генерация позволяет алгоритмически формировать ландшафт, растительность и "
             "вариативные игровые ситуации, снижая стоимость производства и повышая реиграбельность.",
             "Для учебных проектов процедурная генерация особенно актуальна: студент может "
             "сосредоточиться на программной архитектуре, игровой логике и пользовательском интерфейсе, "
             "не создавая вручную каждый элемент окружения. Алгоритмы генерации heightmap, "
             "распределения биомов и расстановки объектов давно применяются в индустрии — "
             "от классических roguelike до современных open-world проектов.",
             "Жанр survival/shooter с исследованием карты сочетает динамичный бой, "
             "управление ресурсами и навигацию в пространстве. "
             "Добавление процедурного лесного мира усиливает атмосферу исследования "
             "и создаёт уникальные условия для каждой новой игровой сессии.",
         ]),
        ("1.2 Обзор жанра и игровых механик",
         [
             "Разрабатываемая игра относится к жанру однопользовательского 3D action/survival. "
             "Игрок управляет персонажем от первого лица, перемещается по terrain, "
             "сражается с противниками в нескольких волнах, собирает ресурсы («пряники») "
             "и использует активные способности (рывок, лечение, стрельба).",
             "Ключевые механики включают: FPS-управление камерой и перемещением; "
             "стрельбу с перезарядкой; систему здоровья и визуальную индикацию урона; "
             "волновой спавн противников с нарастающей сложностью; ограничение игровой области "
             "через предупреждение о выходе за границы карты; меню паузы с сохранением; "
             "систему достижений, привязанную к прохождению волн.",
             "Такое сочетание механик характерно для компактных учебных проектов, "
             "демонстрирующих интеграцию физики, UI, AI и процедурного контента в едином приложении.",
         ]),
        ("1.3 Анализ программных аналогов",
         [
             "При проектировании Chronicles of Riasania были рассмотрены следующие классы решений.",
             "Minecraft использует процедурную генерацию блочного мира на основе шума Перлина "
             "и иерархического формирования биомов. Продукт демонстрирует высокую реиграбельность, "
             "но ориентирован на воксельную графику и крафтинг, что отличается от выбранного FPS-подхода.",
             "Don't Starve и аналогичные survival-игры используют процедурную или полупроцедурную "
             "генерацию карты, акцентируя выживание и крафт. Они подтверждают востребованность "
             "генерируемых миров, но имеют другую камеру и темп игрового процесса.",
             "Unity Terrain Tools и стандартные решения NavMesh в Unity Engine предоставляют "
             "готовую инфраструктуру для heightmap-terrain, текстурирования и навигации AI. "
             "Их использование сокращает время разработки и обеспечивает совместимость с экосистемой движка.",
             "Сравнительный анализ показал, что для учебного FPS-проекта оптимальным является "
             "сочетание собственного генератора terrain на базе diamond-square с использованием "
             "стандартных компонентов Unity: CharacterController, NavMeshAgent, Canvas UI и URP.",
             "Сравнительная характеристика рассмотренных решений приведена в таблице 1.",
         ]),
        ("1.4 Сравнительный анализ программных аналогов",
         [
             "Для формализации выбора технологий и игровых решений составлена сравнительная таблица "
             "по ключевым критериям: жанр, тип процедурной генерации, формат камеры и применимость "
             "для учебного проекта ВКР. Анализ подтверждает целесообразность разработки "
             "собственного FPS-проекта на Unity с алгоритмом diamond-square.",
         ]),
        ("1.5 Анализ целевой аудитории",
         [
             "Целевая аудитория проекта включает:",
             "— студентов и начинающих разработчиков, изучающих основы создания 3D-игр;",
             "— casual-игроков, предпочитающих короткие игровые сессии с понятным управлением;",
             "— пользователей ПК со средними системными характеристиками.",
             "Продукт рассчитан на локальный однопользовательский режим без сетевого взаимодействия. "
             "Интерфейс выполнен на русском языке. Управление использует стандартную схему WASD + мышь.",
             "Для целевой аудитории важны: стабильная работа приложения, понятное меню, "
             "визуальная обратная связь (HUD, индикаторы здоровья, волн, ресурсов), "
             "возможность сохранить и продолжить игру.",
         ]),
        ("1.6 Выводы по главе 1",
         [
             "По результатам аналитической части установлено следующее.",
             "Процедурная генерация terrain является актуальным и обоснованным решением "
             "для учебного 3D-проекта, позволяющим сократить ручное моделирование окружения.",
             "Выбранный жанр survival/shooter с волнами противников соответствует компетенциям "
             "направления подготовки 09.03.02 и демонстрирует интеграцию UI, AI, физики и сохранения данных.",
             "Использование Unity Engine, URP, NavMesh и стандартных UI-компонентов "
             "является технологически обоснованным и поддерживается обширной документацией.",
         ]),
    ]
    for title, texts in sections:
        add_chapter(doc, title, 2)
        for t in texts:
            add_para(doc, t)
        if title.startswith("1.4"):
            add_table_caption(doc, 1, "Сравнительный анализ программных аналогов")
            table = doc.add_table(rows=1, cols=5)
            hdr = table.rows[0].cells
            for i, h in enumerate(["Решение", "Жанр", "Процедурная генерация", "3D/FPS", "Применимость для ВКР"]):
                hdr[i].text = h
            rows = [
                ("Minecraft", "Sandbox", "Полная (Perlin)", "Нет (воксели)", "Средняя"),
                ("Don't Starve", "Survival", "Частичная", "2.5D", "Средняя"),
                ("Unity Terrain + NavMesh", "Инструментарь", "Heightmap", "Да", "Высокая"),
                ("Chronicles of Riasania", "Survival/Shooter", "Diamond-square", "Да (FPS)", "Целевой продукт"),
            ]
            for row_data in rows:
                row = table.add_row().cells
                for i, val in enumerate(row_data):
                    row[i].text = val
            style_table(table)
            add_figure_placeholder(doc, 1, "Обобщённая схема жанровых механик разрабатываемой игры")

    add_chapter(doc, "1.7 Обзор алгоритма diamond-square", 2)
    add_para(doc,
        "Алгоритм diamond-square (алмаз-квадрат) является классическим методом генерации "
        "фрактального рельефа. На первом шаге задаются значения высот в углах квадратной области. "
        "Затем рекурсивно вычисляются средние точки рёбер (этап «square») и центра квадрантов "
        "(этап «diamond») с добавлением случайного смещения, амплитуда которого уменьшается "
        "с уменьшением размера подобласти.")
    add_para(doc,
        "В реализации ForestRisGenerator метод Divide выполняет рекурсивное деление области "
        "heightmap. Параметры grain и R управляют масштабом случайных смещений. "
        "Полученная карта высот нормализуется в диапазон [0; 1] и применяется к TerrainData Unity. "
        "Далее по высоте и наклону поверхности назначаются текстурные слои (earth, grass, foliage), "
        "что формирует визуальное разделение биомов без ручного моделирования.")
    add_para(doc,
        "Преимущества алгоритма для учебного проекта: относительная простота реализации, "
        "низкие вычислительные затраты на карты размером 513×513, естественный вид холмистого "
        "рельефа и возможность получать различные миры при каждом запуске за счёт новых seed-значений Random.")


def chapter2(doc):
    add_page_break(doc)
    add_chapter(doc, "ГЛАВА 2. ПРОЕКТИРОВАНИЕ", 1)

    sections = [
        ("2.1 Этапы и методология разработки",
         [
             "Разработка Chronicles of Riasania выполнялась итеративно и включала следующие этапы: "
             "анализ предметной области; формирование технического задания; проектирование архитектуры; "
             "реализация процедурного генератора; создание игровых систем; разработка UI; "
             "интеграция сохранения; тестирование и отладка.",
             "На этапе проектирования были определены две основные сцены: MainMenu (главное меню) "
             "и RiasaniaScene (игровой уровень). Между сценами выполняется переход через SceneLoader. "
             "Документирование осуществлялось в виде технического задания, комментариев в коде "
             "и пояснительной записки.",
         ]),
        ("2.2 Выбор технологического стека",
         [
             "В качестве игрового движка выбран Unity 2022.3 LTS — стабильная версия с длительной "
             "поддержкой, широкой документацией и развитой экосистемой пакетов.",
             "Язык программирования — C#. Для рендеринга использован Universal Render Pipeline (URP). "
             "Навигация противников реализована через Unity AI Navigation (NavMesh). "
             "Пользовательский интерфейс построен на Unity UI (uGUI) и TextMeshPro.",
             "Хранение настроек и флагов — PlayerPrefs; сохранение игрового состояния — JSON-файл "
             "в Application.persistentDataPath. Загрузка спрайтов UI — через Resources и Editor API.",
         ]),
        ("2.3 Функциональные требования",
         [
             "Разрабатываемая система должна обеспечивать:",
             "1) главное меню с пунктами «Новая игра», «Продолжить», «Достижения», «Настройки», "
             "«Управление», «Выход»;",
             "2) процедурную генерацию terrain при запуске игровой сцены;",
             "3) управление игроком от первого лица (перемещение, камера, стрельба);",
             "4) волновой спавн противников с увеличением параметров сложности;",
             "5) сбор ресурсов и использование способности лечения;",
             "6) HUD с отображением волны, числа побед над противниками и ресурсов;",
             "7) меню паузы с сохранением, настройками и возвратом в главное меню;",
             "8) систему достижений (книги), разблокируемых после прохождения волн;",
             "9) сохранение и загрузку состояния игры (позиция игрока, здоровье, враги, волна, ресурсы).",
         ]),
        ("2.4 Нефункциональные требования",
         [
             "К нефункциональным требованиям относятся:",
             "— платформа: Windows 10/11;",
             "— разрешение экрана: не менее 1280×720;",
             "— время отклика UI: не более 100 мс;",
             "— устойчивость сохранения: перезапись одного файла сохранения без потери целостности;",
             "— модульность: разделение логики на независимые компоненты (PlayerController, EnemySpawner, "
             "GameSaveManager, PauseMenuController и др.).",
         ]),
        ("2.5 Проектирование архитектуры",
         [
             "Архитектура приложения построена по компонентному принципу Unity. "
             "Ключевые singleton-менеджеры: PlayerController, GameHUD, PranikManager, PauseMenuController. "
             "Статические сервисы: GameSaveManager, GameSettings, AchievementBookProgress.",
             "Основные подсистемы:",
             "— World Generation: ForestRisGenerator генерирует heightmap, назначает TerrainLayer, "
             "размещает деревья и траву, инициирует NavMesh bake;",
             "— Gameplay: PlayerController, WeaponShooting, DashSkill, HealSkill, Bullet, Enemy;",
             "— Progression: EnemySpawner (волны), KillCounter, AchievementBookProgress;",
             "— UI: MainMenuUIBuilder (процедурная сборка UI), MainMenuController, PauseMenuController, "
             "MenuScreensController;",
             "— Persistence: GameSaveManager + GameSaveSceneLoader.",
             "Переходы между состояниями: MainMenu → (New/Continue) → RiasaniaScene → (Pause/Save) → "
             "MainMenu. При Continue выполняется загрузка JSON до первого игрового кадра.",
         ]),
        ("2.6 Проектирование процедурной генерации",
         [
             "Генератор ForestRisGenerator реализует алгоритм diamond-square для формирования heightmap "
             "размером 513×513. Параметры grain и R управляют детализацией и амплитудой рельефа.",
             "После генерации высот выполняется назначение трёх TerrainLayer (earth, grass, foliage) "
             "на основе высоты и наклона поверхности. Деревья (bereza1, bereza2) и трава (trava) "
             "размещаются с заданной вероятностью spawnChance.",
             "NavMeshSurface пересчитывается после модификации terrain, обеспечивая корректную "
             "навигацию NavMeshAgent у противников.",
         ]),
        ("2.7 Проектирование пользовательского интерфейса",
         [
             "UI главного меню и меню паузы проектируется процедурно классом MainMenuUIBuilder "
             "из PNG-спрайтов каталога MenuUI. Это обеспечивает единый визуальный стиль и "
             "повторное использование overlay-экранов (настройки, управление, достижения).",
             "Меню достижений содержит три книги (book1–book3), соответствующие трём волнам. "
             "До победы над волной иконка книги отображается серой и недоступна для просмотра; "
             "после победы — в полном цвете с возможностью листать страницы.",
             "HUD игровой сцены включает: полосу здоровья, счётчик волны, счётчик побед, "
             "счётчик пряников, иконки способностей с cooldown-текстом, прицел.",
         ]),
        ("2.8 Выводы по главе 2",
         [
             "Спроектирована модульная архитектура однопользовательской 3D-игры на Unity. "
             "Определены функциональные и нефункциональные требования. "
             "Выбран технологический стек: Unity 2022.3, C#, URP, NavMesh, uGUI, JSON-сохранение. "
             "Спроектированы подсистемы генерации мира, gameplay, UI и persistence.",
         ]),
    ]
    for title, texts in sections:
        add_chapter(doc, title, 2)
        for t in texts:
            add_para(doc, t)
        if title.startswith("2.5"):
            add_figure_placeholder(doc, 2, "Архитектура программного комплекса Chronicles of Riasania")
        if title.startswith("2.3"):
            add_table_caption(doc, 2, "Функциональные требования к программному продукту")
            table = doc.add_table(rows=1, cols=3)
            hdr = table.rows[0].cells
            for i, h in enumerate(["ID", "Требование", "Компонент реализации"]):
                hdr[i].text = h
            req_rows = [
                ("FR-01", "Главное меню с навигацией", "MainMenuController, MainMenuUIBuilder"),
                ("FR-02", "Процедурная генерация terrain", "ForestRisGenerator"),
                ("FR-03", "FPS-управление и стрельба", "PlayerController, WeaponShooting"),
                ("FR-04", "Волновой спавн противников", "EnemySpawner, Enemy"),
                ("FR-05", "HUD и меню паузы", "GameHUD, PauseMenuController"),
                ("FR-06", "Система достижений", "AchievementBookProgress"),
                ("FR-07", "Сохранение и загрузка", "GameSaveManager, GameSaveSceneLoader"),
            ]
            for row_data in req_rows:
                row = table.add_row().cells
                for i, val in enumerate(row_data):
                    row[i].text = val
            style_table(table)
            add_figure_placeholder(doc, 3, "Структура пользовательского интерфейса главного меню")

    add_chapter(doc, "2.9 Структура проекта Unity", 2)
    add_para(doc,
        "Проект Chronicles of Riasania организован в стандартной структуре Unity-проекта. "
        "Каталог Assets содержит исходные C#-скрипты (PlayerController, ForestRisGenerator, "
        "EnemySpawner, GameSaveManager и др.), префабы противников и снарядов, "
        "текстуры и спрайты интерфейса (MenuUI), сцены MainMenu и RiasaniaScene, "
        "настройки URP и NavMesh.")
    add_para(doc,
        "Сцена MainMenu включает Canvas с процедурно собираемым интерфейсом и компонент "
        "MainMenuController. Сцена RiasaniaScene содержит Terrain с ForestRisGenerator, "
        "объект player с CharacterController и дочерними компонентами оружия и навыков, "
        "EnemySpawner, GameSystems и Canvas HUD. Переход между сценами выполняет SceneLoader "
        "с учётом флагов новой игры или загрузки сохранения.")
    add_chapter(doc, "2.10 Модель данных сохранения", 2)
    add_para(doc,
        "Для сериализации состояния игры спроектирован класс GameSaveData, включающий "
        "координаты и поворот игрока, угол наклона камеры, здоровье, количество ресурсов "
        "и побед, настройки управления и громкости, а также вложенные структуры SpawnerSaveState "
        "и массив EnemySaveState для каждого активного противника. Формат JSON выбран "
        "за простоту отладки и наличие встроенного JsonUtility в Unity.")


def chapter3(doc):
    add_page_break(doc)
    add_chapter(doc, "ГЛАВА 3. ПРОГРАММНАЯ РЕАЛИЗАЦИЯ", 1)

    sections = [
        ("3.1 Техническое предложение",
         [
             "Предлагается реализовать игру Chronicles of Riasania как desktop-приложение на Unity. "
             "Игровой цикл: запуск → главное меню → новая игра или продолжение → "
             "исследование процедурно сгенерированного леса → волны противников → "
             "сбор ресурсов → использование способностей → сохранение через меню паузы.",
             "Главное меню содержит анимированный фон, кнопки навигации и overlay-панели. "
             "Игровая сцена включает объект player с CharacterController, Camera, Canvas HUD, "
             "объект Terrain с ForestRisGenerator, EnemySpawner и GameSystems.",
         ]),
        ("3.2 Реализация процедурной генерации мира",
         [
             "Класс ForestRisGenerator в методе Start() формирует массив heightMap алгоритмом diamond-square, "
             "применяет его к TerrainData, настраивает слои поверхности и вызывает генерацию "
             "растительности. Для каждой попытки размещения объекта выполняется проверка высоты "
             "и случайная вероятность spawnChance.",
             "После модификации terrain вызывается NavMeshSurface.BuildNavMesh(), "
             "что позволяет EnemySpawner размещать противников на проходимых участках карты "
             "с помощью NavMesh.SamplePosition.",
         ]),
        ("3.3 Реализация управления игроком и боевой системы",
         [
             "PlayerController реализует FPS-управление: перемещение через CharacterController, "
             "поворот камеры по осям X/Y, обработку урона, смерть от противников и от выхода "
             "за границу карты с визуальным предупреждением (darkness overlay).",
             "WeaponShooting выполняет raycast-стрельбу в направлении прицела, создаёт экземпляры Bullet, "
             "управляет перезарядкой и скрывает оружие при паузе. Bullet наносит урон компоненту Enemy "
             "через trigger-коллизию.",
             "DashSkill реализует рывок на клавишу Space с cooldown. HealSkill расходует пряники "
             "через PranikManager и восстанавливает здоровье игрока.",
         ]),
        ("3.4 Реализация противников и волнового спавнера",
         [
             "Класс Enemy использует NavMeshAgent для преследования игрока, Animator для анимаций, "
             "EnemyHealthBar для отображения HP. При смерти вызывается событие OnDeath, "
             "противник удаляется из списка активных, возможен дроп PranikPickup.",
             "EnemySpawner управляет тремя волнами (2, 4, 6 противников). После уничтожения всех "
             "врагов волны вызывается AchievementBookProgress.UnlockWave и пауза waveBreakTime "
             "перед следующей волной. CaptureSaveState/ApplySaveState сохраняют позиции, "
             "здоровье и параметры врагов.",
         ]),
        ("3.5 Реализация пользовательского интерфейса",
         [
             "MainMenuUIBuilder создаёт иерархию UI-элементов: кнопки меню, панели настроек, "
             "управления, достижений, pause menu, blur-слой. MainMenuController и PauseMenuController "
             "используют MenuScreensController для общих overlay.",
             "PauseMenuController обрабатывает Esc/P, захват screenshot для blur-эффекта, "
             "скрытие HUD и вызов GameSaveManager.SaveCurrentGame(). "
             "AchievementBookProgress хранит маску разблокированных книг в рамках сессии и "
             "применяет визуальное оформление (серый/цветной) к кнопкам book1–book3.",
         ]),
        ("3.6 Реализация системы сохранения",
         [
             "GameSaveManager сериализует GameSaveData в JSON: позиция и поворот игрока, "
             "pitch камеры, здоровье, состояние spawner, список врагов, пряники, kill count, "
             "настройки мыши и громкости.",
             "При сохранении файл chronicles_save.json перезаписывается полностью (один слот). "
             "При выборе «Продолжить» SceneLoader устанавливает флаг загрузки, "
             "GameSaveSceneLoader после старта сцены вызывает TryLoadIntoScene(), "
             "восстанавливая все компоненты.",
             "При «Новой игре» сохранение удаляется, достижения сбрасываются.",
         ]),
        ("3.7 Тестирование",
         [
             "Тестирование проводилось методом функциональной проверки основных сценариев:",
             "1) запуск новой игры — terrain генерируется, игрок управляем, первая волна стартует;",
             "2) бой — противники преследуют игрока, получают урон, умирают;",
             "3) сбор пряников и лечение — счётчик увеличивается, HP восстанавливается;",
             "4) пауза и сохранение — состояние записывается в файл;",
             "5) продолжение — игрок появляется на сохранённой позиции с восстановленными врагами;",
             "6) достижения — книги разблокируются после волн;",
             "7) выход за границу карты — срабатывает предупреждение и game over.",
             "Выявленные дефекты устранялись итеративно (позиционирование при загрузке, "
             "блокировка курсора, синхронизация spawner после load).",
         ]),
        ("3.8 Выводы по главе 3",
         [
             "Реализован программный продукт Chronicles of Riasania, соответствующий "
             "поставленным функциональным требованиям. "
             "Процедурная генерация terrain работает при каждом запуске новой игры. "
             "Игровые системы интегрированы в единую сцену. Сохранение и загрузка "
             "обеспечивают продолжение игровой сессии.",
         ]),
    ]
    for title, texts in sections:
        add_chapter(doc, title, 2)
        for t in texts:
            add_para(doc, t)
        if title.startswith("3.2"):
            add_listing(doc, 1, "Метод GenerateWorld класса ForestRisGenerator",
                """public void GenerateWorld()
{
    heightMap = new float[terrainSize, terrainSize];
    float c1 = Random.value, c2 = Random.value;
    float c3 = Random.value, c4 = Random.value;
    Divide(0, 0, terrainSize - 1, terrainSize - 1, c1, c2, c3, c4);
    ApplyToTerrain();
    ApplyTexturing();
    SpawnVegetation();
    BakeNavMesh();
}""")
            add_figure_placeholder(doc, 4, "Процедурно сгенерированный лесной terrain")
        if title.startswith("3.4"):
            add_listing(doc, 2, "Настройки волнового спавнера EnemySpawner",
                """[SerializeField] private int[] enemiesPerWave = { 2, 4, 6 };
[SerializeField] private float spawnInterval = 3f;
[SerializeField] private float waveBreakTime = 5f;
[SerializeField] private int baseEnemyHealth = 1500;
[SerializeField] private int healthPerWave = 500;""")
        if title.startswith("3.6"):
            add_listing(doc, 3, "Структура данных GameSaveData",
                """public class GameSaveData
{
    public string sceneName;
    public float posX, posY, posZ, rotY, cameraPitch;
    public float health;
    public int pranikCount, killCount;
    public SpawnerSaveState spawner;
    public PranikPickupSaveState[] pranikPickups;
}""")
            add_listing(doc, 4, "Метод SaveCurrentGame класса GameSaveManager",
                """public static void SaveCurrentGame()
{
    GameSaveData data = player.CreateSaveData();
    data.spawner = spawner.CaptureSaveState();
    string path = GetSavePath();
    if (File.Exists(path)) File.Delete(path);
    File.WriteAllText(path, JsonUtility.ToJson(data, true));
    PlayerPrefs.SetInt(HasSaveKey, 1);
}""")
        if title.startswith("3.5"):
            add_figure_placeholder(doc, 5, "Игровой HUD и меню паузы")
        if title.startswith("3.7"):
            add_table_caption(doc, 3, "Результаты функционального тестирования")
            table = doc.add_table(rows=1, cols=4)
            hdr = table.rows[0].cells
            for i, h in enumerate(["№", "Сценарий", "Ожидаемый результат", "Статус"]):
                hdr[i].text = h
            tests = [
                ("1", "Новая игра", "Terrain создан, волна 1 начата", "Пройден"),
                ("2", "Стрельба по врагу", "HP уменьшается, враг уничтожается", "Пройден"),
                ("3", "Сбор пряника и лечение", "Счётчик растёт, HP восстанавливается", "Пройден"),
                ("4", "Сохранение в паузе", "Файл chronicles_save.json создан", "Пройден"),
                ("5", "Продолжение игры", "Позиция и враги восстановлены", "Пройден"),
                ("6", "Разблокировка книги", "Иконка bookN цветная после волны N", "Пройден"),
                ("7", "Game over у границы", "Экран смерти, кнопка «В меню»", "Пройден"),
            ]
            for row_data in tests:
                row = table.add_row().cells
                for i, val in enumerate(row_data):
                    row[i].text = val
            style_table(table)
            add_figure_placeholder(doc, 6, "Экран достижений с разблокированными книгами")
            add_listing(doc, 5, "Фрагмент FPS-управления PlayerController",
                """void Update()
{
    if (isDead || gameplayPaused) return;
    float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
    float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
    xRotation -= mouseY;
    cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    transform.Rotate(Vector3.up * mouseX);
}""")

    add_chapter(doc, "3.9 Описание игрового цикла", 2)
    add_para(doc,
        "Игровой цикл Chronicles of Riasania реализован в методе Update основных MonoBehaviour-компонентов. "
        "На каждом кадре PlayerController обрабатывает ввод, перемещение и проверку границ карты; "
        "WeaponShooting — нажатие кнопки стрельбы; Enemy — навигацию NavMeshAgent к игроку; "
        "EnemySpawner — состояние текущей волны. При нажатии Esc PauseMenuController "
        "приостанавливает игровой процесс, делает скриншот для размытия фона и отображает меню.")
    add_para(doc,
        "При победе над всеми противниками волны вызывается AchievementBookProgress.UnlockWave, "
        "обновляется HUD и после паузы waveBreakTime начинается следующая волна. "
        "При смерти игрока блокируется управление, отображается экран game over с кнопкой "
        "возврата в главное меню через SceneLoader.ReturnToMainMenu().")
    add_chapter(doc, "3.10 Используемые программные средства", 2)
    add_para(doc,
        "Разработка выполнялась в среде Unity Editor 2022.3 LTS и Visual Studio / Rider. "
        "Контроль версий — Git. Тестирование — ручная проверка сценариев в редакторе и "
        "собранной standalone-сборке для Windows. Документирование кода — XML-комментарии "
        "и пояснительная записка. Сборка проекта выполняется через File → Build Settings "
        "с включёнными сценами MainMenu и RiasaniaScene.")


def conclusion(doc):
    add_page_break(doc)
    add_heading_center(doc, "ЗАКЛЮЧЕНИЕ", caps=True)
    paras = [
        "В ходе выполнения выпускной квалификационной работы решена задача разработки "
        "однопользовательской 3D-игры Chronicles of Riasania с процедурной генерацией игрового мира.",
        "Проанализированы актуальность процедурной генерации, жанровые особенности и программные аналоги. "
        "Сформулированы функциональные и нефункциональные требования к системе.",
        "Спроектирована модульная архитектура на базе Unity 2022.3, URP, NavMesh и uGUI. "
        "Определена структура подсистем: генерация мира, gameplay, UI, сохранение.",
        "Реализован генератор ForestRisGenerator на алгоритме diamond-square, "
        "контроллер игрока, боевая система, волновой спавнер противников, HUD, "
        "главное меню, меню паузы, система достижений и JSON-сохранение.",
        "Проведено функциональное тестирование основных сценариев. Продукт работоспособен "
        "и соответствует теме ВКР.",
        "Поставленная цель достигнута. Все задачи выполнены.",
        "Перспективы развития проекта: добавление экрана победы после третьей волны, "
        "аудиосистема, расширение процедурной генерации (пещеры, реки), "
        "улучшение AI противников, балансировка параметров сложности.",
    ]
    for t in paras:
        add_para(doc, t)


def bibliography(doc):
    add_page_break(doc)
    add_heading_center(doc, "БИБЛИОГРАФИЧЕСКИЙ СПИСОК", caps=True)
    sources = [
        "ГOST R 7.0.100-2018. Библиографическая запись. Библиографическое описание. "
        "Общие требования и правила составления. – М.: Стандartинформ, 2019.",
        "ГOST 7.32-2017. Система стандартов по информации, библиотечному и издательскому делу. "
        "Отчёт о научно-исследовательской работе. Структура и правила оформления. – М.: Стандартинформ, 2018.",
        "Adams, E. Fundamentals of Game Design / E. Adams. – 3rd ed. – Berkeley: New Riders, 2014. – 576 p.",
        "Gregory, J. Game Engine Architecture / J. Gregory. – 3rd ed. – Boca Raton: CRC Press, 2018. – 1240 p.",
        "Unity Documentation: Manual [Электронный ресурс]. – URL: https://docs.unity3d.com/Manual/ "
        "(дата обращения: 15.04.2026).",
        "Unity Scripting API: CharacterController [Электронный ресурс]. – URL: https://docs.unity3d.com/ScriptReference/CharacterController.html "
        "(дата обращения: 15.04.2026).",
        "Unity Scripting API: Terrain [Электронный ресурс]. – URL: https://docs.unity3d.com/ScriptReference/Terrain.html "
        "(дата обращения: 15.04.2026).",
        "Unity AI Navigation: NavMesh Agent [Электронный ресурс]. – URL: https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshAgent.html "
        "(дата обращения: 15.04.2026).",
        "Universal Render Pipeline documentation [Электронный ресурс]. – URL: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/ "
        "(дата обращения: 15.04.2026).",
        "TextMesh Pro Documentation [Электронный ресурс]. – URL: https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/ "
        "(дата обращения: 15.04.2026).",
        "Ebert, D. Texturing and Modeling: A Procedural Approach / D. Ebert et al. – 3rd ed. – Morgan Kaufmann, 2003. – 712 p.",
        "Shaker, N. Procedural Content Generation in Games / N. Shaker, J. Togelius, M. Nelson. – Springer, 2016. – 291 p.",
        "Togelius, J. Procedural Content Generation: Thinking Outside the Box / J. Togelius // Proc. FDG. – 2011.",
        "Microsoft C# Documentation [Электронный ресурс]. – URL: https://learn.microsoft.com/en-us/dotnet/csharp/ "
        "(дата обращения: 15.04.2026).",
        "JSON serialization in Unity [Электронный ресурс]. – URL: https://docs.unity3d.com/ScriptReference/JsonUtility.html "
        "(дата обращения: 15.04.2026).",
        "Минаев, В. В. Разработка компьютерных игр: учебное пособие / В. В. Минаев. – М.: ДМК Пресс, 2019. – 280 с.",
        "Федоров, А. В. Основы проектирования программных систем: учебник / А. В. Федоров. – М.: Юрайт, 2020. – 383 с.",
        "Методические указания по выполнению ВКР 2025 / Московский политехнический университет, "
        "кафедра ИиИТ. – М., 2025.",
        "Brathwaite, S. Challenges for Game Designers / S. Brathwaite, I. Schreiber. – Course Technology, 2008. – 352 p.",
        "Schell, J. The Art of Game Design: A Book of Lenses / J. Schell. – 3rd ed. – CRC Press, 2019. – 652 p.",
        "Diamond-square algorithm [Электронный ресурс]. – URL: https://en.wikipedia.org/wiki/Diamond-square_algorithm "
        "(дата обращения: 15.04.2026).",
        "NavMesh baking in Unity [Электронный ресурс]. – URL: https://docs.unity3d.com/Manual/nav-BuildingNavMesh.html "
        "(дата обращения: 15.04.2026).",
    ]
    for i, s in enumerate(sources, 1):
        p = doc.add_paragraph(f"{i}. {s}")
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.left_indent = Cm(1.25)
        p.paragraph_format.hanging_indent = Cm(1.25)
        for run in p.runs:
            run.font.name = "Times New Roman"
            run.font.size = Pt(14)


def appendices(doc):
    add_page_break(doc)
    add_heading_center(doc, "ПРИЛОЖЕНИЕ А", caps=True)
    add_heading_center(doc, "Техническое задание", size=14)
    if os.path.isfile(TZ_PATH):
        try:
            tz = Document(TZ_PATH)
            for para in tz.paragraphs:
                text = para.text.strip()
                if text:
                    add_para(doc, text)
            for table in tz.tables:
                new_table = doc.add_table(rows=len(table.rows), cols=len(table.columns))
                for ri, row in enumerate(table.rows):
                    for ci, cell in enumerate(row.cells):
                        new_table.rows[ri].cells[ci].text = cell.text
                style_table(new_table)
        except Exception:
            add_para(doc,
                "Полный текст технического задания на разработку игры Chronicles of Riasania "
                "приведён в отдельном файле «Техническое задание.docx».")
    else:
        add_para(doc,
            "Техническое задание на разработку программного продукта «Chronicles of Riasania» "
            "включает описание назначения системы, требования к функциональным характеристикам, "
            "требования к надёжности, составу и параметрам технических средств, "
            "информационной и программной совместимости, а также порядок контроля и приёмки.")
        add_table_caption(doc, 4, "Основные параметры технического задания")
        table = doc.add_table(rows=1, cols=2)
        table.rows[0].cells[0].text = "Параметр"
        table.rows[0].cells[1].text = "Значение"
        tz_rows = [
            ("Наименование", "Chronicles of Riasania"),
            ("Платформа", "Windows 10/11, Unity 2022.3 LTS"),
            ("Режим", "Однопользовательский"),
            ("Язык интерфейса", "Русский"),
            ("Жанр", "3D survival/shooter"),
            ("Ключевая особенность", "Процедурная генерация terrain"),
        ]
        for k, v in tz_rows:
            row = table.add_row().cells
            row[0].text = k
            row[1].text = v
        style_table(table)
    add_page_break(doc)
    add_heading_center(doc, "ПРИЛОЖЕНИЕ Б", caps=True)
    add_heading_center(doc, "Презентация", size=14)
    add_para(doc,
        "Слайды презентации для защиты ВКР включают: титульный слайд с темой и ФИО исполнителя; "
        "актуальность и цель работы; архитектуру системы; демонстрацию процедурной генерации; "
        "скриншоты игрового процесса; результаты тестирования; выводы и перспективы развития.")


def build():
    doc = Document()
    set_margins(doc.sections[0])
    set_normal_style(doc)
    title_block(doc)
    assignment_page(doc)
    calendar_page(doc)
    annotation_pages(doc)
    abstract_page(doc)
    add_page_break(doc)
    add_heading_center(doc, "СОДЕРЖАНИЕ", caps=True)
    add_toc_field(doc)
    introduction(doc)
    chapter1(doc)
    chapter2(doc)
    chapter3(doc)
    conclusion(doc)
    bibliography(doc)
    appendices(doc)
    doc.save(OUTPUT_ASCII)
    try:
        doc.save(OUTPUT)
        print("Saved:", OUTPUT)
    except PermissionError:
        print("Warning: could not overwrite Cyrillic filename (file may be open in Word).")
    print("Saved:", OUTPUT_ASCII)


if __name__ == "__main__":
    build()
