using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

class GenArchDiagrams
{
    static readonly Font TitleFont = new Font("Segoe UI", 18, FontStyle.Bold);
    static readonly Font HeaderFont = new Font("Segoe UI", 11, FontStyle.Bold);
    static readonly Font BodyFont = new Font("Consolas", 9.5f, FontStyle.Regular);
    static readonly Font LabelFont = new Font("Segoe UI", 9, FontStyle.Italic);
    static readonly Font TreeFont = new Font("Consolas", 11, FontStyle.Bold);
    static readonly Font TreeDescFont = new Font("Segoe UI", 10.5f, FontStyle.Regular);

    static void Main(string[] args)
    {
        string outDir = args[0];
        DrawUmlClassDiagram(Path.Combine(outDir, "diagram_uml_classes.png"));
        DrawErDiagram(Path.Combine(outDir, "diagram_er_postgres.png"));
        Console.WriteLine("Updated UML and ER diagrams.");
    }

    static Graphics CreateCanvas(Bitmap bmp)
    {
        var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.White);
        return g;
    }

    static void DrawBox(Graphics g, int x, int y, int w, int h, Color headerColor, string title, string[] rows, int splitAt = -1)
    {
        var rect = new Rectangle(x, y, w, h);
        using (var bg = new SolidBrush(Color.White))
            g.FillRectangle(bg, rect);
        using (var hdr = new SolidBrush(headerColor))
            g.FillRectangle(hdr, x, y, w, 30);
        using (var border = new Pen(Color.FromArgb(45, 55, 72), 1.6f))
            g.DrawRectangle(border, rect);

        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(title, HeaderFont, Brushes.White, new RectangleF(x, y, w, 30), sf);

        int cy = y + 36;
        for (int i = 0; i < rows.Length; i++)
        {
            if (i == splitAt)
            {
                using (var sep = new Pen(Color.FromArgb(160, 174, 192), 1f))
                    g.DrawLine(sep, x + 1, cy - 3, x + w - 1, cy - 3);
                cy += 4;
            }
            g.DrawString(rows[i], BodyFont, Brushes.Black, x + 8, cy);
            cy += 18;
        }
    }

    static void DrawArrow(Graphics g, Point p1, Point p2, bool dashed)
    {
        using (var pen = new Pen(Color.FromArgb(85, 98, 118), 1.6f))
        {
            if (dashed) pen.DashStyle = DashStyle.Dash;
            pen.CustomEndCap = new AdjustableArrowCap(5, 6);
            g.DrawLine(pen, p1, p2);
        }
    }

    static void DrawLine(Graphics g, Point p1, Point p2, string label = null, int lxOff = 0, int lyOff = 0)
    {
        using (var pen = new Pen(Color.FromArgb(45, 55, 72), 1.5f))
            g.DrawLine(pen, p1, p2);
        if (!string.IsNullOrEmpty(label))
        {
            int mx = (p1.X + p2.X) / 2 + lxOff;
            int my = (p1.Y + p2.Y) / 2 + lyOff;
            var sz = g.MeasureString(label, LabelFont);
            g.FillRectangle(Brushes.White, mx - 2, my - 2, sz.Width + 4, sz.Height + 2);
            g.DrawString(label, LabelFont, Brushes.Black, mx, my);
        }
    }

    static void DrawUmlClassDiagram(string path)
    {
        using (var bmp = new Bitmap(1680, 1140))
        using (var g = CreateCanvas(bmp))
        {
            var sfTitle = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("Рисунок 2.1 — UML-диаграмма классов системы (ASP.NET Core + ADO.NET)", TitleFont, Brushes.Black, new RectangleF(0, 16, 1680, 36), sfTitle);

            Color cModel = Color.FromArgb(30, 78, 121);
            Color cRepo = Color.FromArgb(91, 58, 140);
            Color cSvc = Color.FromArgb(39, 103, 73);
            Color cCtrl = Color.FromArgb(166, 86, 30);

            // Draw lines underneath boxes first so nothing overlaps box text
            DrawLine(g, new Point(330, 150), new Point(390, 150), "1..*", -15, -20);
            DrawLine(g, new Point(670, 150), new Point(740, 150), "1..*", -15, -20);
            DrawLine(g, new Point(1020, 150), new Point(1100, 150), "*..1", -15, -20);
            DrawLine(g, new Point(160, 250), new Point(160, 315), "1..*", 8, -10);
            DrawLine(g, new Point(260, 250), new Point(540, 315), "1..*", 10, -22);
            // Like -> Track routed cleanly along y=455 (below ListenHistory)
            DrawLine(g, new Point(310, 440), new Point(1255, 440), null);
            DrawLine(g, new Point(1255, 440), new Point(1255, 270), "1..*", 8, 20);
            // ListenHistory -> Track
            DrawLine(g, new Point(720, 365), new Point(1160, 270), "1..*", -10, -22);

            // Dependency arrows drawn before boxes (clear gaps)
            DrawArrow(g, new Point(450, 560), new Point(400, 560), true);
            DrawArrow(g, new Point(450, 745), new Point(380, 620), true);
            DrawArrow(g, new Point(170, 930), new Point(170, 825), true);
            DrawArrow(g, new Point(240, 930), new Point(490, 650), true);
            DrawArrow(g, new Point(500, 930), new Point(980, 835), true);
            DrawArrow(g, new Point(560, 930), new Point(1380, 825), true);
            DrawArrow(g, new Point(850, 930), new Point(950, 650), true);
            DrawArrow(g, new Point(1180, 930), new Point(740, 840), true);
            DrawArrow(g, new Point(1480, 930), new Point(780, 840), true);

            // Row 1: Models
            DrawBox(g, 40, 75, 290, 175, cModel, "User (Models)", new[] {
                "+ Id : int", "+ UserName : string", "+ Email : string", "+ PasswordHash : string",
                "+ Role : string", "+ IsBlocked : bool", "+ CreatedAt : DateTime"
            });
            DrawBox(g, 390, 75, 280, 160, cModel, "Playlist (Models)", new[] {
                "+ Id : int", "+ Name : string", "+ Description : string?", "+ UserId : int",
                "+ CreatedAt : DateTime", "+ Tracks : List<PlaylistTrack>"
            });
            DrawBox(g, 740, 75, 280, 175, cModel, "PlaylistTrack (Models)", new[] {
                "+ PlaylistId : int", "+ TrackId : int", "+ Position : int", "+ AddedAt : DateTime",
                "+ Track : Track?"
            });
            DrawBox(g, 1100, 75, 320, 195, cModel, "Track (Models)", new[] {
                "+ Id : int", "+ JamendoId : string", "+ Title : string", "+ Artist : string",
                "+ Genre : string", "+ AudioUrl : string", "+ CoverUrl : string", "+ Duration : int"
            });

            DrawBox(g, 80, 315, 260, 125, cModel, "Like (Models)", new[] {
                "+ Id : int", "+ UserId : int", "+ TrackId : int", "+ CreatedAt : DateTime"
            });
            DrawBox(g, 440, 315, 280, 140, cModel, "ListenHistory (Models)", new[] {
                "+ Id : int", "+ UserId : int", "+ TrackId : int", "+ ListenedAt : DateTime", "+ IsFullPlay : bool"
            });

            // Row 2: Data / ADO.NET
            DrawBox(g, 40, 500, 360, 120, cRepo, "DbConnectionFactory : IDbConnectionFactory", new[] {
                "- _dataSource : NpgsqlDataSource",
                "+ CreateConnectionAsync() : NpgsqlConnection"
            }, 1);

            DrawBox(g, 450, 495, 370, 155, cRepo, "UserRepository : IUserRepository", new[] {
                "- _factory : IDbConnectionFactory",
                "+ GetByIdAsync(id) / GetByEmailAsync(email)",
                "+ ExistsByEmailOrUserNameAsync(email, name)",
                "+ CreateAsync(user) / GetAllAsync()",
                "+ SetBlockedAsync(userId, isBlocked)"
            }, 1);

            DrawBox(g, 850, 495, 410, 155, cRepo, "PlaylistRepository : IPlaylistRepository", new[] {
                "- _factory : IDbConnectionFactory",
                "+ GetByUserAsync(userId) / GetDetailAsync(id)",
                "+ CreateAsync(...) / UpdateAsync(...) / DeleteAsync",
                "+ AddTrackAsync(...) / RemoveTrackAsync(...)"
            }, 1);

            DrawBox(g, 1290, 495, 350, 155, cRepo, "TrackRepository : ITrackRepository", new[] {
                "- _factory : IDbConnectionFactory",
                "+ UpsertRangeAsync(tracks)",
                "+ GetByIdAsync(id)",
                "+ GetRecommendedByGenresAsync(uid, genres)"
            }, 1);

            // Row 3: Services & InteractionRepo
            DrawBox(g, 40, 690, 360, 135, cSvc, "AuthService : IAuthService", new[] {
                "- _config : IConfiguration",
                "+ HashPassword(pw) / VerifyPassword(pw, h)",
                "+ GenerateJwtToken(user) : string"
            }, 1);

            DrawBox(g, 450, 690, 410, 150, cRepo, "InteractionRepository : IInteractionRepository", new[] {
                "- _factory : IDbConnectionFactory",
                "+ AddLikeAsync(...) / RemoveLikeAsync(...) / IsLiked",
                "+ RecordHistoryAsync(...) / GetHistoryAsync(...)",
                "+ GetLikedGenresAsync(...) / GetStatsAsync()"
            }, 1);

            DrawBox(g, 900, 690, 350, 145, cSvc, "JamendoService : IJamendoService", new[] {
                "- _http : HttpClient", "- _cache : IMemoryCache", "- _trackRepo : ITrackRepository",
                "+ SearchAsync(query, genre, artist)", "+ GetApiMetrics()"
            }, 3);

            DrawBox(g, 1290, 690, 350, 135, cSvc, "RecommendationService", new[] {
                "- _interactionRepo : IInteractionRepository", "- _trackRepo : ITrackRepository",
                "+ GetRecommendationsAsync(userId)"
            }, 2);

            // Row 4: Controllers
            DrawBox(g, 40, 930, 290, 145, cCtrl, "AuthController", new[] {
                "- _userRepo, _authService",
                "+ Register(dto) / Login(dto)",
                "+ Logout() / Me()"
            }, 1);

            DrawBox(g, 360, 930, 320, 145, cCtrl, "TracksController", new[] {
                "- _jamendo, _trackRepo, _recService",
                "+ Search(request) / GetStream(id)",
                "+ Like(id) / Unlike(id)",
                "+ Recommendations()"
            }, 1);

            DrawBox(g, 710, 930, 310, 145, cCtrl, "PlaylistsController", new[] {
                "- _playlistRepo, _trackRepo",
                "+ GetMine() / GetById(id)",
                "+ Create(dto) / Rename(id) / Delete(id)",
                "+ AddTrack(id) / RemoveTrack(id)"
            }, 1);

            DrawBox(g, 1050, 930, 280, 130, cCtrl, "HistoryController", new[] {
                "- _interactionRepo, _trackRepo",
                "+ GetMine() / Record(dto)"
            }, 1);

            DrawBox(g, 1360, 930, 280, 140, cCtrl, "AdminController", new[] {
                "- _userRepo, _interactionRepo",
                "+ GetUsers() / BlockUser(id)",
                "+ Stats()"
            }, 1);

            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    static void DrawErDiagram(string path)
    {
        using (var bmp = new Bitmap(1520, 880))
        using (var g = CreateCanvas(bmp))
        {
            var sfTitle = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("Рисунок 2.2 — ER-диаграмма базы данных PostgreSQL", TitleFont, Brushes.Black, new RectangleF(0, 16, 1520, 36), sfTitle);

            Color cTbl = Color.FromArgb(30, 78, 121);

            // Draw relation lines underneath boxes cleanly
            DrawLine(g, new Point(400, 155), new Point(520, 155), "1 —< (CASCADE)", -45, -22);
            DrawLine(g, new Point(710, 230), new Point(880, 365), "1 —< (CASCADE)", 10, -15);
            DrawLine(g, new Point(1220, 280), new Point(1100, 365), "1 —< (NO ACTION)", 10, -10);
            DrawLine(g, new Point(190, 265), new Point(190, 580), "1 —< (CASCADE)", 8, -10);
            // tracks -> likes routed cleanly below playlist_tracks (via y=535)
            DrawLine(g, new Point(1300, 280), new Point(1300, 535), null);
            DrawLine(g, new Point(1300, 535), new Point(490, 620), "1 —< (NO ACTION)", -10, -24);
            // users -> listen_history
            DrawLine(g, new Point(310, 265), new Point(910, 610), "1 —< (CASCADE)", -90, 14);
            // tracks -> listen_history
            DrawLine(g, new Point(1380, 280), new Point(1380, 660), "1 —< (NO ACTION)", -120, -10);
            DrawLine(g, new Point(1380, 660), new Point(1300, 660), null);

            DrawBox(g, 50, 85, 350, 180, cTbl, "users", new[] {
                "id : SERIAL (PK)",
                "user_name : VARCHAR(100) (UNIQUE)",
                "email : VARCHAR(256) (UNIQUE)",
                "password_hash : TEXT",
                "role : VARCHAR(20)",
                "is_blocked : BOOLEAN",
                "created_at : TIMESTAMPTZ"
            });

            DrawBox(g, 520, 85, 390, 145, cTbl, "playlists", new[] {
                "id : SERIAL (PK)",
                "name : VARCHAR(200) (UNIQUE с user_id)",
                "description : VARCHAR(1000)",
                "user_id : INTEGER (FK -> users.id)",
                "created_at : TIMESTAMPTZ"
            });

            DrawBox(g, 1040, 85, 410, 195, cTbl, "tracks", new[] {
                "id : SERIAL (PK)",
                "jamendo_id : VARCHAR(50) (UNIQUE)",
                "title : VARCHAR(300)",
                "artist : VARCHAR(300)",
                "genre : VARCHAR(100) (INDEX)",
                "audio_url : VARCHAR(500)",
                "cover_url : VARCHAR(500)",
                "duration : INTEGER"
            });

            DrawBox(g, 800, 365, 370, 125, cTbl, "playlist_tracks", new[] {
                "playlist_id : INTEGER (PK, FK -> playlists.id)",
                "track_id : INTEGER (PK, FK -> tracks.id)",
                "position : INTEGER",
                "added_at : TIMESTAMPTZ"
            });

            DrawBox(g, 110, 580, 380, 130, cTbl, "likes", new[] {
                "id : SERIAL (PK)",
                "user_id : INTEGER (FK -> users.id)",
                "track_id : INTEGER (FK -> tracks.id)",
                "created_at : TIMESTAMPTZ",
                "UNIQUE (user_id, track_id)"
            });

            DrawBox(g, 910, 600, 390, 140, cTbl, "listen_history", new[] {
                "id : SERIAL (PK)",
                "user_id : INTEGER (FK -> users.id)",
                "track_id : INTEGER (FK -> tracks.id)",
                "listened_at : TIMESTAMPTZ",
                "is_full_play : BOOLEAN"
            });

            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
