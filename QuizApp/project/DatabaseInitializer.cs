using System;
using System.Linq;
using System.Windows.Forms;

namespace ModernQuizApp
{
    public class DatabaseInitializer
    {
        private readonly QuizDbContext _context;

        public DatabaseInitializer(QuizDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {

            _context.Database.EnsureCreated();
            var categoryCount = _context.Categories.Count();
            var questionCount = _context.Questions.Count();
            if (categoryCount > 0 && questionCount == 0)
            {
                MessageBox.Show(
                    "Database has categories but no questions. Reseeding questions...",
                    "Database Issue",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                SeedQuestions();
            }
      
            else if (categoryCount > 0 && questionCount > 0)
            {
                return; 
            }
           
            else if (categoryCount == 0)
            {
                SeedCategories();
                SeedQuestions();
            }

      
            var finalCategoryCount = _context.Categories.Count();
            var finalQuestionCount = _context.Questions.Count();

            if (finalCategoryCount == 0 || finalQuestionCount == 0)
            {
                throw new Exception($"Database seeding failed! Categories: {finalCategoryCount}, Questions: {finalQuestionCount}");
            }
        }

        private void SeedCategories()
        {
            var categories = new[]
            {
                new Category { Name = "Mathematics", Description = "Math problems and calculations" },
                new Category { Name = "History", Description = "Historical events and figures" },
                new Category { Name = "Geography", Description = "World geography and locations" },
                new Category { Name = "Science", Description = "Scientific concepts and discoveries" }
            };

            _context.Categories.AddRange(categories);
            _context.SaveChanges();
        }

        private void SeedQuestions()
        {
            var mathCategory = _context.Categories.First(c => c.Name == "Mathematics");
            var historyCategory = _context.Categories.First(c => c.Name == "History");
            var geoCategory = _context.Categories.First(c => c.Name == "Geography");
            var scienceCategory = _context.Categories.First(c => c.Name == "Science");

            var questions = new[]
            {
                // Mathematics - 15 questions
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 15 × 12?", OptionA = "170", OptionB = "180", OptionC = "190", OptionD = "200", CorrectAnswer = "180", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is the square root of 144?", OptionA = "10", OptionB = "11", OptionC = "12", OptionD = "13", CorrectAnswer = "12", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 20% of 250?", OptionA = "40", OptionB = "50", OptionC = "60", OptionD = "70", CorrectAnswer = "50", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "If a triangle has angles of 60°, 60°, and 60°, what type is it?", OptionA = "Right", OptionB = "Isosceles", OptionC = "Equilateral", OptionD = "Scalene", CorrectAnswer = "Equilateral", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is the value of π (pi) to 2 decimal places?", OptionA = "3.12", OptionB = "3.14", OptionC = "3.16", OptionD = "3.18", CorrectAnswer = "3.14", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 7 × 8?", OptionA = "54", OptionB = "56", OptionC = "58", OptionD = "60", CorrectAnswer = "56", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 144 ÷ 12?", OptionA = "10", OptionB = "11", OptionC = "12", OptionD = "13", CorrectAnswer = "12", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 25²?", OptionA = "525", OptionB = "625", OptionC = "725", OptionD = "825", CorrectAnswer = "625", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is the next prime number after 7?", OptionA = "9", OptionB = "10", OptionC = "11", OptionD = "13", CorrectAnswer = "11", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "How many degrees are in a right angle?", OptionA = "45", OptionB = "60", OptionC = "90", OptionD = "180", CorrectAnswer = "90", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 15% of 200?", OptionA = "20", OptionB = "25", OptionC = "30", OptionD = "35", CorrectAnswer = "30", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is the cube of 3?", OptionA = "9", OptionB = "18", OptionC = "27", OptionD = "36", CorrectAnswer = "27", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "How many sides does a hexagon have?", OptionA = "5", OptionB = "6", OptionC = "7", OptionD = "8", CorrectAnswer = "6", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is 1000 ÷ 25?", OptionA = "30", OptionB = "35", OptionC = "40", OptionD = "45", CorrectAnswer = "40", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = mathCategory.Id, QuestionText = "What is the sum of angles in a triangle?", OptionA = "90°", OptionB = "180°", OptionC = "270°", OptionD = "360°", CorrectAnswer = "180°", Difficulty = DifficultyLevel.Medium },

                // History - 15 questions
                new Question { CategoryId = historyCategory.Id, QuestionText = "In what year did World War II end?", OptionA = "1943", OptionB = "1944", OptionC = "1945", OptionD = "1946", CorrectAnswer = "1945", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Who was the first President of the United States?", OptionA = "Thomas Jefferson", OptionB = "George Washington", OptionC = "John Adams", OptionD = "Benjamin Franklin", CorrectAnswer = "George Washington", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Which ancient wonder is still standing today?", OptionA = "Colossus of Rhodes", OptionB = "Hanging Gardens", OptionC = "Great Pyramid of Giza", OptionD = "Lighthouse of Alexandria", CorrectAnswer = "Great Pyramid of Giza", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "In which year did Christopher Columbus reach America?", OptionA = "1490", OptionB = "1492", OptionC = "1494", OptionD = "1496", CorrectAnswer = "1492", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Who painted the Mona Lisa?", OptionA = "Michelangelo", OptionB = "Raphael", OptionC = "Leonardo da Vinci", OptionD = "Donatello", CorrectAnswer = "Leonardo da Vinci", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = historyCategory.Id, QuestionText = "The French Revolution began in which year?", OptionA = "1776", OptionB = "1789", OptionC = "1799", OptionD = "1804", CorrectAnswer = "1789", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Who was the first person to walk on the moon?", OptionA = "Buzz Aldrin", OptionB = "Neil Armstrong", OptionC = "Yuri Gagarin", OptionD = "John Glenn", CorrectAnswer = "Neil Armstrong", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Which empire built Machu Picchu?", OptionA = "Aztec", OptionB = "Maya", OptionC = "Inca", OptionD = "Olmec", CorrectAnswer = "Inca", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "In which year did the Berlin Wall fall?", OptionA = "1987", OptionB = "1988", OptionC = "1989", OptionD = "1990", CorrectAnswer = "1989", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Who was known as the 'Iron Lady'?", OptionA = "Angela Merkel", OptionB = "Margaret Thatcher", OptionC = "Indira Gandhi", OptionD = "Golda Meir", CorrectAnswer = "Margaret Thatcher", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Which Roman emperor built a famous wall in Britain?", OptionA = "Caesar", OptionB = "Augustus", OptionC = "Hadrian", OptionD = "Nero", CorrectAnswer = "Hadrian", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "The Industrial Revolution began in which country?", OptionA = "France", OptionB = "Germany", OptionC = "England", OptionD = "United States", CorrectAnswer = "England", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Who discovered penicillin?", OptionA = "Louis Pasteur", OptionB = "Alexander Fleming", OptionC = "Marie Curie", OptionD = "Jonas Salk", CorrectAnswer = "Alexander Fleming", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = historyCategory.Id, QuestionText = "Which city was the capital of the Byzantine Empire?", OptionA = "Rome", OptionB = "Athens", OptionC = "Constantinople", OptionD = "Alexandria", CorrectAnswer = "Constantinople", Difficulty = DifficultyLevel.Hard },
                new Question { CategoryId = historyCategory.Id, QuestionText = "The Magna Carta was signed in which year?", OptionA = "1066", OptionB = "1215", OptionC = "1415", OptionD = "1492", CorrectAnswer = "1215", Difficulty = DifficultyLevel.Hard },

                // Geography - 15 questions
                new Question { CategoryId = geoCategory.Id, QuestionText = "What is the capital of France?", OptionA = "London", OptionB = "Berlin", OptionC = "Paris", OptionD = "Rome", CorrectAnswer = "Paris", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which is the largest ocean on Earth?", OptionA = "Atlantic", OptionB = "Pacific", OptionC = "Indian", OptionD = "Arctic", CorrectAnswer = "Pacific", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Mount Everest is located in which mountain range?", OptionA = "Alps", OptionB = "Andes", OptionC = "Himalayas", OptionD = "Rockies", CorrectAnswer = "Himalayas", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which country has the most natural lakes?", OptionA = "United States", OptionB = "Russia", OptionC = "Canada", OptionD = "Brazil", CorrectAnswer = "Canada", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "What is the longest river in the world?", OptionA = "Amazon", OptionB = "Nile", OptionC = "Yangtze", OptionD = "Mississippi", CorrectAnswer = "Nile", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which desert is the largest hot desert in the world?", OptionA = "Gobi", OptionB = "Sahara", OptionC = "Arabian", OptionD = "Kalahari", CorrectAnswer = "Sahara", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "What is the capital of Australia?", OptionA = "Sydney", OptionB = "Melbourne", OptionC = "Canberra", OptionD = "Brisbane", CorrectAnswer = "Canberra", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which country is known as the Land of the Rising Sun?", OptionA = "China", OptionB = "Japan", OptionC = "South Korea", OptionD = "Thailand", CorrectAnswer = "Japan", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "The Amazon rainforest is primarily located in which country?", OptionA = "Colombia", OptionB = "Peru", OptionC = "Brazil", OptionD = "Venezuela", CorrectAnswer = "Brazil", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which European country has the most volcanoes?", OptionA = "Italy", OptionB = "Iceland", OptionC = "Greece", OptionD = "Norway", CorrectAnswer = "Iceland", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "What is the smallest country in the world?", OptionA = "Monaco", OptionB = "Vatican City", OptionC = "San Marino", OptionD = "Liechtenstein", CorrectAnswer = "Vatican City", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which strait separates Africa from Europe?", OptionA = "Bering Strait", OptionB = "Strait of Gibraltar", OptionC = "Bosphorus", OptionD = "Strait of Malacca", CorrectAnswer = "Strait of Gibraltar", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Lake Baikal, the world's deepest lake, is in which country?", OptionA = "Mongolia", OptionB = "China", OptionC = "Russia", OptionD = "Kazakhstan", CorrectAnswer = "Russia", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = geoCategory.Id, QuestionText = "The Great Barrier Reef is off the coast of which country?", OptionA = "Indonesia", OptionB = "Philippines", OptionC = "Australia", OptionD = "New Zealand", CorrectAnswer = "Australia", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = geoCategory.Id, QuestionText = "Which city is located on two continents?", OptionA = "Cairo", OptionB = "Istanbul", OptionC = "Moscow", OptionD = "Dubai", CorrectAnswer = "Istanbul", Difficulty = DifficultyLevel.Medium },

                // Science - 15 questions
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the chemical symbol for gold?", OptionA = "Go", OptionB = "Gd", OptionC = "Au", OptionD = "Ag", CorrectAnswer = "Au", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "How many bones are in the adult human body?", OptionA = "186", OptionB = "206", OptionC = "226", OptionD = "246", CorrectAnswer = "206", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the speed of light?", OptionA = "300,000 km/s", OptionB = "150,000 km/s", OptionC = "450,000 km/s", OptionD = "600,000 km/s", CorrectAnswer = "300,000 km/s", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the largest planet in our solar system?", OptionA = "Saturn", OptionB = "Jupiter", OptionC = "Neptune", OptionD = "Uranus", CorrectAnswer = "Jupiter", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is H2O commonly known as?", OptionA = "Hydrogen", OptionB = "Oxygen", OptionC = "Water", OptionD = "Hydrogen Peroxide", CorrectAnswer = "Water", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the powerhouse of the cell?", OptionA = "Nucleus", OptionB = "Ribosome", OptionC = "Mitochondria", OptionD = "Chloroplast", CorrectAnswer = "Mitochondria", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What gas do plants absorb from the atmosphere?", OptionA = "Oxygen", OptionB = "Nitrogen", OptionC = "Carbon Dioxide", OptionD = "Hydrogen", CorrectAnswer = "Carbon Dioxide", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the atomic number of carbon?", OptionA = "4", OptionB = "6", OptionC = "8", OptionD = "12", CorrectAnswer = "6", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "Who developed the theory of relativity?", OptionA = "Isaac Newton", OptionB = "Albert Einstein", OptionC = "Galileo Galilei", OptionD = "Stephen Hawking", CorrectAnswer = "Albert Einstein", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the smallest unit of life?", OptionA = "Atom", OptionB = "Molecule", OptionC = "Cell", OptionD = "Organism", CorrectAnswer = "Cell", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What type of blood cells fight infections?", OptionA = "Red blood cells", OptionB = "White blood cells", OptionC = "Platelets", OptionD = "Plasma cells", CorrectAnswer = "White blood cells", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the pH of pure water?", OptionA = "5", OptionB = "6", OptionC = "7", OptionD = "8", CorrectAnswer = "7", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "Which planet is known as the Red Planet?", OptionA = "Venus", OptionB = "Mars", OptionC = "Mercury", OptionD = "Saturn", CorrectAnswer = "Mars", Difficulty = DifficultyLevel.Easy },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "What is the study of earthquakes called?", OptionA = "Meteorology", OptionB = "Geology", OptionC = "Seismology", OptionD = "Volcanology", CorrectAnswer = "Seismology", Difficulty = DifficultyLevel.Medium },
                new Question { CategoryId = scienceCategory.Id, QuestionText = "How many chromosomes do humans have?", OptionA = "23", OptionB = "46", OptionC = "48", OptionD = "52", CorrectAnswer = "46", Difficulty = DifficultyLevel.Medium }
            };

            _context.Questions.AddRange(questions);
            _context.SaveChanges();
        }
    }
}