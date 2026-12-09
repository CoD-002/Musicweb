using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

class GenWireframes
{
    static readonly Font TitleFont = new Font("Segoe UI", 16, FontStyle.Bold);
    static readonly Font BlockDarkFont = new Font("Segoe UI", 11, FontStyle.Bold);
    static readonly Font BlockLightFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
    static readonly Font SmallFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);

    static readonly Color DarkGray = Color.FromArgb(115, 115, 115);
    static readonly Color MidGray = Color.FromArgb(158, 158, 158);
    static readonly Color LightGray = Color.FromArgb(224, 224, 224);
    static readonly Color PanelGray = Color.FromArgb(242, 242, 242);

    static void Main(string[] args)
    {
        string outDir = args[0];
        DrawSearch1440(Path.Combine(outDir, "wireframe_search_1440.png"));
        DrawSearch1024(Path.Combine(outDir, "wireframe_search_1024.png"));
        DrawPlaylists1440(Path.Combine(outDir, "wireframe_playlists_1440.png"));
        Console.WriteLine("Wireframes generated.");
    }

    static Graphics CreateCanvas(Bitmap bmp, string title, int w)
    {
        var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString(title, TitleFont, Brushes.Black, new RectangleF(0, 12, w, 32), sf);
        return g;
    }

    static void Box(Graphics g, int x, int y, int w, int h, Color fill, string text, Brush textBrush, Font font = null)
    {
        using (var b = new SolidBrush(fill))
            g.FillRectangle(b, x, y, w, h);
        using (var p = new Pen(Color.FromArgb(90, 90, 90), 1))
            g.DrawRectangle(p, x, y, w, h);
        if (!string.IsNullOrEmpty(text))
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, font ?? BlockDarkFont, textBrush, new RectangleF(x + 4, y + 2, w - 8, h - 4), sf);
        }
    }

    static void DrawSearch1440(string path)
    {
        using (var bmp = new Bitmap(1440, 860))
        using (var g = CreateCanvas(bmp, "Прототип 1 — Главная страница «Поиск и плеер» (ширина 1440 px)", 1440)) {

        Box(g, 20, 55, 1400, 785, PanelGray, "", Brushes.Black);
        Box(g, 35, 68, 1370, 62, LightGray, "", Brushes.Black);
        g.DrawString("ШАПКА", SmallFont, Brushes.Black, 42, 70);
        Box(g, 50, 88, 180, 34, DarkGray, "ЛОГОТИП", Brushes.White);
        Box(g, 260, 88, 720, 34, DarkGray, "НАВИГАЦИЯ (Поиск | Плейлисты | Рекомендации | История)", Brushes.White);
        Box(g, 1020, 88, 220, 34, MidGray, "ПРОФИЛЬ ПОЛЬЗОВАТЕЛЯ", Brushes.White);
        Box(g, 1260, 88, 130, 34, DarkGray, "ВЫХОД", Brushes.White);

        Box(g, 35, 145, 1370, 72, LightGray, "", Brushes.Black);
        g.DrawString("ПАНЕЛЬ ПОИСКА И ФИЛЬТРАЦИИ", SmallFont, Brushes.Black, 42, 147);
        Box(g, 50, 170, 540, 36, DarkGray, "ПОЛЕ ПОИСКА ПО НАЗВАНИЮ", Brushes.White);
        Box(g, 610, 170, 260, 36, DarkGray, "ФИЛЬТР: ЖАНР", Brushes.White);
        Box(g, 890, 170, 320, 36, DarkGray, "ФИЛЬТР: ИСПОЛНИТЕЛЬ", Brushes.White);
        Box(g, 1230, 170, 160, 36, DarkGray, "КНОПКА «НАЙТИ»", Brushes.White);

        Box(g, 35, 232, 1370, 505, LightGray, "", Brushes.Black);
        g.DrawString("СПИСОК КАРТОЧЕК ТРЕКОВ (3 КОЛОНКИ)", SmallFont, Brushes.Black, 42, 236);

        int cw = 425, ch = 220, gap = 25;
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                int cx = 50 + c * (cw + gap);
                int cy = 262 + r * (ch + 18);
                Box(g, cx, cy, cw, ch, MidGray, "", Brushes.White);
                Box(g, cx + 12, cy + 12, cw - 24, 88, DarkGray, "ОБЛОЖКА ТРЕКА", Brushes.White);
                Box(g, cx + 12, cy + 108, cw - 24, 46, LightGray, "НАЗВАНИЕ / ИСПОЛНИТЕЛЬ / ЖАНР", Brushes.Black, BlockLightFont);
                Box(g, cx + 12, cy + 164, 115, 40, DarkGray, "СЛУШАТЬ", Brushes.White, BlockLightFont);
                Box(g, cx + 137, cy + 164, 105, 40, DarkGray, "ЛАЙК", Brushes.White, BlockLightFont);
                Box(g, cx + 252, cy + 164, 160, 40, DarkGray, "+ В ПЛЕЙЛИСТ", Brushes.White, BlockLightFont);
            }
        }

        Box(g, 35, 750, 1370, 76, DarkGray, "", Brushes.White);
        Box(g, 50, 764, 340, 48, MidGray, "ТЕКУЩИЙ ТРЕК И ОБЛОЖКА", Brushes.White, BlockLightFont);
        Box(g, 410, 764, 980, 48, LightGray, "ВЕБ-ПЛЕЕР (<audio>: ПУСК/ПАУЗА, ПОЛОСА ПРОГРЕССА, ГРОМКОСТЬ)", Brushes.Black, BlockLightFont);

        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    static void DrawSearch1024(string path)
    {
        using (var bmp = new Bitmap(1024, 860))
        using (var g = CreateCanvas(bmp, "Прототип 2 — Адаптивный вид «Поиск и плеер» (мин. ширина 1024 px)", 1024)) {

        Box(g, 20, 55, 984, 785, PanelGray, "", Brushes.Black);
        Box(g, 35, 68, 954, 62, LightGray, "", Brushes.Black);
        g.DrawString("ШАПКА (1024 px)", SmallFont, Brushes.Black, 42, 70);
        Box(g, 48, 88, 150, 34, DarkGray, "ЛОГОТИП", Brushes.White, BlockLightFont);
        Box(g, 212, 88, 520, 34, DarkGray, "НАВИГАЦИЯ", Brushes.White, BlockLightFont);
        Box(g, 746, 88, 120, 34, MidGray, "ПРОФИЛЬ", Brushes.White, BlockLightFont);
        Box(g, 878, 88, 98, 34, DarkGray, "ВЫХОД", Brushes.White, BlockLightFont);

        Box(g, 35, 145, 954, 108, LightGray, "", Brushes.Black);
        g.DrawString("ПЕРЕСТРОЕНИЕ ФИЛЬТРОВ В 2 РЯДА", SmallFont, Brushes.Black, 42, 147);
        Box(g, 48, 168, 460, 34, DarkGray, "ПОЛЕ ПОИСКА ПО НАЗВАНИЮ", Brushes.White, BlockLightFont);
        Box(g, 524, 168, 452, 34, DarkGray, "ФИЛЬТР: ЖАНР", Brushes.White, BlockLightFont);
        Box(g, 48, 210, 680, 34, DarkGray, "ФИЛЬТР: ИСПОЛНИТЕЛЬ", Brushes.White, BlockLightFont);
        Box(g, 744, 210, 232, 34, DarkGray, "КНОПКА «НАЙТИ»", Brushes.White, BlockLightFont);

        Box(g, 35, 268, 954, 468, LightGray, "", Brushes.Black);
        g.DrawString("СПИСОК КАРТОЧЕК ТРЕКОВ (2 КОЛОНКИ)", SmallFont, Brushes.Black, 42, 272);

        int cw = 450, ch = 205, gap = 28;
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                int cx = 48 + c * (cw + gap);
                int cy = 298 + r * (ch + 16);
                Box(g, cx, cy, cw, ch, MidGray, "", Brushes.White);
                Box(g, cx + 12, cy + 10, cw - 24, 78, DarkGray, "ОБЛОЖКА ТРЕКА", Brushes.White, BlockLightFont);
                Box(g, cx + 12, cy + 96, cw - 24, 44, LightGray, "НАЗВАНИЕ / ИСПОЛНИТЕЛЬ / ЖАНР", Brushes.Black, BlockLightFont);
                Box(g, cx + 12, cy + 150, 120, 40, DarkGray, "СЛУШАТЬ", Brushes.White, BlockLightFont);
                Box(g, cx + 142, cy + 150, 110, 40, DarkGray, "ЛАЙК", Brushes.White, BlockLightFont);
                Box(g, cx + 262, cy + 150, 176, 40, DarkGray, "+ В ПЛЕЙЛИСТ", Brushes.White, BlockLightFont);
            }
        }

        Box(g, 35, 750, 954, 76, DarkGray, "", Brushes.White);
        Box(g, 48, 764, 260, 48, MidGray, "ТЕКУЩИЙ ТРЕК", Brushes.White, BlockLightFont);
        Box(g, 322, 764, 654, 48, LightGray, "ВЕБ-ПЛЕЕР (<audio>)", Brushes.Black, BlockLightFont);

        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    static void DrawPlaylists1440(string path)
    {
        using (var bmp = new Bitmap(1440, 860))
        using (var g = CreateCanvas(bmp, "Прототип 3 — Управление плейлистами и страница плейлиста (ширина 1440 px)", 1440)) {

        // Left screen: Playlists list
        Box(g, 20, 55, 680, 785, PanelGray, "", Brushes.Black);
        g.DrawString("ЭКРАН А: СПИСОК ПЛЕЙЛИСТОВ (/playlists)", BlockLightFont, Brushes.Black, 35, 62);
        Box(g, 35, 90, 650, 56, DarkGray, "ШАПКА + НАВИГАЦИЯ + ВЫХОД", Brushes.White);

        Box(g, 35, 162, 650, 118, LightGray, "", Brushes.Black);
        g.DrawString("ФОРМА СОЗДАНИЯ ПЛЕЙЛИСТА", SmallFont, Brushes.Black, 45, 166);
        Box(g, 50, 192, 260, 36, DarkGray, "ПОЛЕ «НАЗВАНИЕ»", Brushes.White, BlockLightFont);
        Box(g, 325, 192, 210, 36, DarkGray, "ПОЛЕ «ОПИСАНИЕ»", Brushes.White, BlockLightFont);
        Box(g, 550, 192, 120, 36, DarkGray, "СОЗДАТЬ", Brushes.White, BlockLightFont);
        Box(g, 50, 236, 620, 30, MidGray, "СООБЩЕНИЕ ОШИБКИ ВАЛИДАЦИИ / УСПЕХА", Brushes.White, SmallFont);

        Box(g, 35, 296, 650, 438, LightGray, "", Brushes.Black);
        g.DrawString("СПИСОК ПЛЕЙЛИСТОВ ПОЛЬЗОВАТЕЛЯ", SmallFont, Brushes.Black, 45, 302);
        for (int i = 0; i < 3; i++)
        {
            int py = 334 + i * 126;
            Box(g, 50, py, 620, 108, MidGray, "", Brushes.White);
            Box(g, 66, py + 14, 330, 38, DarkGray, "НАЗВАНИЕ ПЛЕЙЛИСТА (ССЫЛКА)", Brushes.White, BlockLightFont);
            Box(g, 66, py + 60, 330, 32, LightGray, "ОПИСАНИЕ И СЧЁТЧИК ТРЕКОВ", Brushes.Black, SmallFont);
            Box(g, 412, py + 32, 130, 42, DarkGray, "ПЕРЕИМЕНОВАТЬ", Brushes.White, SmallFont);
            Box(g, 552, py + 32, 102, 42, DarkGray, "УДАЛИТЬ", Brushes.White, SmallFont);
        }

        Box(g, 35, 750, 650, 74, DarkGray, "ВЕБ-ПЛЕЕР (<audio>)", Brushes.White);

        // Transition arrow
        using (var pen = new Pen(Color.FromArgb(40, 40, 40), 3))
        {
            pen.CustomEndCap = new AdjustableArrowCap(6, 7);
            g.DrawLine(pen, 698, 390, 742, 390);
        }

        // Right screen: Playlist Detail
        Box(g, 740, 55, 680, 785, PanelGray, "", Brushes.Black);
        g.DrawString("ЭКРАН Б: СТРАНИЦА ПЛЕЙЛИСТА (/playlists/:id)", BlockLightFont, Brushes.Black, 755, 62);
        Box(g, 755, 90, 650, 56, DarkGray, "ШАПКА + НАВИГАЦИЯ + ВЫХОД", Brushes.White);

        Box(g, 755, 162, 650, 118, LightGray, "", Brushes.Black);
        Box(g, 770, 178, 220, 34, MidGray, "← НАЗАД К ПЛЕЙЛИСТАМ", Brushes.White, SmallFont);
        Box(g, 770, 222, 620, 44, DarkGray, "ЗАГОЛОВОК И ОПИСАНИЕ ПЛЕЙЛИСТА", Brushes.White, BlockLightFont);

        Box(g, 755, 296, 650, 438, LightGray, "", Brushes.Black);
        g.DrawString("СПИСОК ТРЕКОВ ПЛЕЙЛИСТА (2 КОЛОНКИ)", SmallFont, Brushes.Black, 765, 302);
        for (int r = 0; r < 2; r++)
        {
            for (int c = 0; c < 2; c++)
            {
                int cx = 770 + c * 316;
                int cy = 334 + r * 195;
                Box(g, cx, cy, 300, 178, MidGray, "", Brushes.White);
                Box(g, cx + 10, cy + 10, 280, 62, DarkGray, "ОБЛОЖКА", Brushes.White, SmallFont);
                Box(g, cx + 10, cy + 80, 280, 40, LightGray, "НАЗВАНИЕ И ИСПОЛНИТЕЛЬ", Brushes.Black, SmallFont);
                Box(g, cx + 10, cy + 128, 134, 38, DarkGray, "СЛУШАТЬ", Brushes.White, SmallFont);
                Box(g, cx + 156, cy + 128, 134, 38, DarkGray, "УДАЛИТЬ", Brushes.White, SmallFont);
            }
        }

        Box(g, 755, 750, 650, 74, DarkGray, "ВЕБ-ПЛЕЕР (<audio>)", Brushes.White);

        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
