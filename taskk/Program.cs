namespace taskk
{
    namespace Examination_task
    {
        public abstract class Question
        {
            public string Text { get; set; }
            public int Mark { get; set; }
            public string Level { get; set; }
            public string CorrectAnswer { get; set; }

            public Question(string text, int mark, string level, string correctAnswer)
            {
                Text = text;
                Mark = mark;
                Level = level;
                CorrectAnswer = correctAnswer;
            }

            public abstract void Display();
        }

        public class TrueFalseQuestion : Question
        {
            public TrueFalseQuestion(string text, int mark, string level, string correctAnswer)
                : base(text, mark, level, correctAnswer) { }

            public override void Display()
            {
                Console.WriteLine($"{Text} (True/False)");
            }
        }

        public class ChooseOneQuestion : Question
        {
            public List<string> Options { get; set; }

            public ChooseOneQuestion(string text, int mark, string level, List<string> options, string correctAnswer)
                : base(text, mark, level, correctAnswer)
            {
                Options = options;
            }

            public override void Display()
            {
                Console.WriteLine(Text);
                for (int i = 0; i < Options.Count; i++)
                    Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public class MultipleChoiceQuestion : Question
        {
            public List<string> Options { get; set; }

            public MultipleChoiceQuestion(string text, int mark, string level, List<string> options, string correctAnswer)
                : base(text, mark, level, correctAnswer)
            {
                Options = options;
            }

            public override void Display()
            {
                Console.WriteLine(Text);
                for (int i = 0; i < Options.Count; i++)
                    Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public class QuestionList
        {
            public List<Question> Questions { get; set; } = new List<Question>();

            public void AddQuestion(Question q)
            {
                Questions.Add(q);
            }

            public int TotalMarks()
            {
                int total = 0;
                foreach (var q in Questions)
                    total += q.Mark;
                return total;
            }
        }

        public abstract class Exam
        {
            public DateTime ExamDate { get; set; }
            public int NumberOfQuestions { get; set; }
            public int Grade { get; protected set; }
            public int MarkOfExam { get; set; }

            public Exam(DateTime examDate, int numberOfQuestions)
            {
                ExamDate = examDate;
                NumberOfQuestions = numberOfQuestions;
            }

            public abstract void ShowExam(QuestionList questionList);
        }

        public class PracticeExam : Exam
        {
            public PracticeExam(DateTime examDate, int numberOfQuestions)
                : base(examDate, numberOfQuestions) { }

            public override void ShowExam(QuestionList questionList)
            {
                Grade = 0;
                MarkOfExam = questionList.TotalMarks();

                foreach (var q in questionList.Questions)
                {
                    q.Display();
                    Console.Write("Your answer: ");
                    string answer = Console.ReadLine();

                    if (answer.Trim().ToLower() == q.CorrectAnswer.Trim().ToLower())
                    {
                        Grade += q.Mark;
                    }
                    Console.WriteLine();
                }
            }
        }

        class Program
        {
            static void Main()
            {
                QuestionList questionList = new QuestionList();

                Console.WriteLine(" Doctor Mode: Add Questions ");
                Console.Write("How many questions you want? ");
                int numQuestions = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < numQuestions; i++)
                {
                    Console.WriteLine($"Question {i + 1}:");
                    Console.WriteLine("Type of Question you want?");
                    Console.WriteLine("1 - True or False");
                    Console.WriteLine("2 - Choose one question");
                    Console.WriteLine("3 - Multiple choice question");
                    int type = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter question level: ");
                    string level = Console.ReadLine();

                    Console.Write("Enter the question: ");
                    string text = Console.ReadLine();

                    Console.Write("Question mark: ");
                    int mark = Convert.ToInt32(Console.ReadLine());

                    if (type == 1)
                    {
                        Console.Write("Correct answer (True/False): ");
                        string correct = Console.ReadLine();
                        questionList.AddQuestion(new TrueFalseQuestion(text, mark, level, correct));
                    }
                    else if (type == 2)
                    {
                        List<string> options = new List<string>();
                        for (int j = 0; j < 3; j++)
                        {
                            Console.Write($"Option {j + 1}: ");
                            options.Add(Console.ReadLine());
                        }
                        Console.Write("Correct answer (enter option number): ");
                        string correct = Console.ReadLine();
                        questionList.AddQuestion(new ChooseOneQuestion(text, mark, level, options, correct));
                    }
                    else if (type == 3)
                    {
                        List<string> options = new List<string>();
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"Option {j + 1}: ");
                            options.Add(Console.ReadLine());
                        }
                        Console.Write("Correct answer(s) (comma separated option numbers): ");
                        string correct = Console.ReadLine();
                        questionList.AddQuestion(new MultipleChoiceQuestion(text, mark, level, options, correct));
                    }
                }

                Console.WriteLine(" Student Mode: Start Exam ");
                Exam exam = new PracticeExam(DateTime.Now, questionList.Questions.Count);
                exam.ShowExam(questionList);
                Console.WriteLine($"Your grade is: {exam.Grade} from {exam.MarkOfExam}");
            }
        }

    }

}
