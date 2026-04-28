using QuizZone.API.Models;

namespace QuizZone.API.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        var categories = new[]
        {
            new Category { Name = "Science",    TagClass = "tag-science", BgColor = "#e8faf1", TextColor = "#1a7a4a" },
            new Category { Name = "Math",       TagClass = "tag-math",    BgColor = "#fff3e0", TextColor = "#e65100" },
            new Category { Name = "History",    TagClass = "tag-history", BgColor = "#e8eaf6", TextColor = "#3949ab" },
            new Category { Name = "Language",   TagClass = "tag-lang",    BgColor = "#fce4ec", TextColor = "#c2185b" },
            new Category { Name = "Geography",  TagClass = "tag-geo",     BgColor = "#e0f7fa", TextColor = "#00838f" },
            new Category { Name = "Technology", TagClass = "tag-tech",    BgColor = "#f3e5f5", TextColor = "#7b1fa2" },
        };
        db.Categories.AddRange(categories);
        db.SaveChanges();

        var users = new[]
        {
            new User { Username = "Amir K.",   Email = "amir@example.com",    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), TotalScore = 980, QuizzesTaken = 12, TotalCorrect = 89,  TotalAnswered = 120 },
            new User { Username = "Dilnoza S.",Email = "dilnoza@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), TotalScore = 870, QuizzesTaken = 10, TotalCorrect = 78,  TotalAnswered = 100 },
            new User { Username = "Bobur T.",  Email = "bobur@example.com",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), TotalScore = 810, QuizzesTaken = 9,  TotalCorrect = 73,  TotalAnswered = 90  },
            new User { Username = "Yusuf",     Email = "yusuf@example.com",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), TotalScore = 720, QuizzesTaken = 15, TotalCorrect = 55,  TotalAnswered = 75  },
            new User { Username = "Kamola N.", Email = "kamola@example.com",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"), TotalScore = 640, QuizzesTaken = 8,  TotalCorrect = 58,  TotalAnswered = 80  },
        };
        db.Users.AddRange(users);
        db.SaveChanges();

        var sci = categories[0]; var math = categories[1];
        var hist = categories[2]; var lang = categories[3];
        var geo = categories[4]; var tech = categories[5];

        var quizzes = new List<Quiz>
        {
            new Quiz
            {
                Title = "Human biology fundamentals", CategoryId = sci.Id,
                Difficulty = Difficulty.Easy, TimeLimitMinutes = 5, PlayCount = 342,
                Questions = new List<Question>
                {
                    new Question { Text = "What is the powerhouse of the cell that produces energy through cellular respiration?", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "Nucleus",          IsCorrect = false },
                            new Answer { Text = "Mitochondria",     IsCorrect = true  },
                            new Answer { Text = "Ribosome",         IsCorrect = false },
                            new Answer { Text = "Golgi apparatus",  IsCorrect = false },
                        }
                    },
                    new Question { Text = "How many chambers does the human heart have?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "2", IsCorrect = false },
                            new Answer { Text = "3", IsCorrect = false },
                            new Answer { Text = "4", IsCorrect = true  },
                            new Answer { Text = "5", IsCorrect = false },
                        }
                    },
                    new Question { Text = "What is the largest organ in the human body?", OrderNumber = 3,
                        Answers = new List<Answer> {
                            new Answer { Text = "Liver",  IsCorrect = false },
                            new Answer { Text = "Brain",  IsCorrect = false },
                            new Answer { Text = "Lungs",  IsCorrect = false },
                            new Answer { Text = "Skin",   IsCorrect = true  },
                        }
                    },
                    new Question { Text = "Which blood type is the universal donor?", OrderNumber = 4,
                        Answers = new List<Answer> {
                            new Answer { Text = "A+",  IsCorrect = false },
                            new Answer { Text = "O-",  IsCorrect = true  },
                            new Answer { Text = "AB+", IsCorrect = false },
                            new Answer { Text = "B-",  IsCorrect = false },
                        }
                    },
                    new Question { Text = "How many bones are in the adult human body?", OrderNumber = 5,
                        Answers = new List<Answer> {
                            new Answer { Text = "186", IsCorrect = false },
                            new Answer { Text = "206", IsCorrect = true  },
                            new Answer { Text = "226", IsCorrect = false },
                            new Answer { Text = "246", IsCorrect = false },
                        }
                    },
                }
            },
            new Quiz
            {
                Title = "Algebra & equations challenge", CategoryId = math.Id,
                Difficulty = Difficulty.Hard, TimeLimitMinutes = 8, PlayCount = 198,
                Questions = new List<Question>
                {
                    new Question { Text = "Solve for x: 2x + 5 = 13", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "x = 3", IsCorrect = false },
                            new Answer { Text = "x = 4", IsCorrect = true  },
                            new Answer { Text = "x = 5", IsCorrect = false },
                            new Answer { Text = "x = 6", IsCorrect = false },
                        }
                    },
                    new Question { Text = "What is the quadratic formula?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "x = (-b ± √(b²-4ac)) / 2a", IsCorrect = true  },
                            new Answer { Text = "x = (b ± √(b²+4ac)) / 2a",  IsCorrect = false },
                            new Answer { Text = "x = (-b ± √(b²-4ac)) / a",  IsCorrect = false },
                            new Answer { Text = "x = (-b ± √(b+4ac)) / 2a",  IsCorrect = false },
                        }
                    },
                    new Question { Text = "What is 7² - 3²?", OrderNumber = 3,
                        Answers = new List<Answer> {
                            new Answer { Text = "30", IsCorrect = false },
                            new Answer { Text = "40", IsCorrect = true  },
                            new Answer { Text = "50", IsCorrect = false },
                            new Answer { Text = "58", IsCorrect = false },
                        }
                    },
                }
            },
            new Quiz
            {
                Title = "World War II timeline", CategoryId = hist.Id,
                Difficulty = Difficulty.Medium, TimeLimitMinutes = 10, PlayCount = 275,
                Questions = new List<Question>
                {
                    new Question { Text = "In which year did World War II begin?", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "1935", IsCorrect = false },
                            new Answer { Text = "1937", IsCorrect = false },
                            new Answer { Text = "1939", IsCorrect = true  },
                            new Answer { Text = "1941", IsCorrect = false },
                        }
                    },
                    new Question { Text = "Which event brought the United States into WWII?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "Battle of Britain",          IsCorrect = false },
                            new Answer { Text = "Attack on Pearl Harbor",     IsCorrect = true  },
                            new Answer { Text = "Invasion of Normandy",       IsCorrect = false },
                            new Answer { Text = "Fall of Paris",              IsCorrect = false },
                        }
                    },
                    new Question { Text = "In which year did WWII end?", OrderNumber = 3,
                        Answers = new List<Answer> {
                            new Answer { Text = "1943", IsCorrect = false },
                            new Answer { Text = "1944", IsCorrect = false },
                            new Answer { Text = "1945", IsCorrect = true  },
                            new Answer { Text = "1946", IsCorrect = false },
                        }
                    },
                }
            },
            new Quiz
            {
                Title = "English vocabulary builder", CategoryId = lang.Id,
                Difficulty = Difficulty.Easy, TimeLimitMinutes = 12, PlayCount = 421,
                Questions = new List<Question>
                {
                    new Question { Text = "What does 'ubiquitous' mean?", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "Rare and unusual",  IsCorrect = false },
                            new Answer { Text = "Present everywhere",IsCorrect = true  },
                            new Answer { Text = "Very large",        IsCorrect = false },
                            new Answer { Text = "Extremely fast",    IsCorrect = false },
                        }
                    },
                    new Question { Text = "What is the antonym of 'benevolent'?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "Kind",      IsCorrect = false },
                            new Answer { Text = "Generous",  IsCorrect = false },
                            new Answer { Text = "Malevolent",IsCorrect = true  },
                            new Answer { Text = "Neutral",   IsCorrect = false },
                        }
                    },
                }
            },
            new Quiz
            {
                Title = "World capitals quiz", CategoryId = geo.Id,
                Difficulty = Difficulty.Medium, TimeLimitMinutes = 6, PlayCount = 310,
                Questions = new List<Question>
                {
                    new Question { Text = "What is the capital of Australia?", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "Sydney",   IsCorrect = false },
                            new Answer { Text = "Melbourne",IsCorrect = false },
                            new Answer { Text = "Canberra", IsCorrect = true  },
                            new Answer { Text = "Brisbane", IsCorrect = false },
                        }
                    },
                    new Question { Text = "What is the capital of Canada?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "Toronto",  IsCorrect = false },
                            new Answer { Text = "Vancouver",IsCorrect = false },
                            new Answer { Text = "Montreal", IsCorrect = false },
                            new Answer { Text = "Ottawa",   IsCorrect = true  },
                        }
                    },
                    new Question { Text = "What is the capital of Brazil?", OrderNumber = 3,
                        Answers = new List<Answer> {
                            new Answer { Text = "São Paulo",   IsCorrect = false },
                            new Answer { Text = "Rio de Janeiro",IsCorrect = false },
                            new Answer { Text = "Brasília",    IsCorrect = true  },
                            new Answer { Text = "Salvador",    IsCorrect = false },
                        }
                    },
                }
            },
            new Quiz
            {
                Title = "Programming basics test", CategoryId = tech.Id,
                Difficulty = Difficulty.Hard, TimeLimitMinutes = 9, PlayCount = 187,
                Questions = new List<Question>
                {
                    new Question { Text = "What does 'OOP' stand for?", OrderNumber = 1,
                        Answers = new List<Answer> {
                            new Answer { Text = "Object-Oriented Programming", IsCorrect = true  },
                            new Answer { Text = "Object-Oriented Process",     IsCorrect = false },
                            new Answer { Text = "Operational Output Processing",IsCorrect = false },
                            new Answer { Text = "Optimized Object Protocol",   IsCorrect = false },
                        }
                    },
                    new Question { Text = "Which data structure uses LIFO order?", OrderNumber = 2,
                        Answers = new List<Answer> {
                            new Answer { Text = "Queue",  IsCorrect = false },
                            new Answer { Text = "Stack",  IsCorrect = true  },
                            new Answer { Text = "Tree",   IsCorrect = false },
                            new Answer { Text = "Graph",  IsCorrect = false },
                        }
                    },
                    new Question { Text = "What does HTTP stand for?", OrderNumber = 3,
                        Answers = new List<Answer> {
                            new Answer { Text = "HyperText Transfer Protocol", IsCorrect = true  },
                            new Answer { Text = "High Transfer Text Protocol", IsCorrect = false },
                            new Answer { Text = "Hyperlink Text Transfer Protocol", IsCorrect = false },
                            new Answer { Text = "HyperText Transmission Protocol", IsCorrect = false },
                        }
                    },
                }
            },
        };

        db.Quizzes.AddRange(quizzes);
        db.SaveChanges();
    }
}
