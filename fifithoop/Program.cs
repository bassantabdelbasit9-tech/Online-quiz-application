using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication6
{
    class User
    {
        public string Name{ get; set; }
        public string Password{ get; set; }
        public string Email {  get; set; }
        public User(string name, string password, string email)
        {
            Name = name;
            Password = password;
            Email = email;
        }
        public void ViowScores(List<Quiz>quizzes)
        {
            for(int i = 0;i<quizzes.Count;i++)
            {
                Console.WriteLine(quizzes[i].Quiz_name+ "the score = " + quizzes[i].Score);
            }

        }
    }
    class Quiz
    {
        public string Quiz_name {  get; set; }
        public int Number_of_question {  get; set; }
        public double Score {  get; set; }
        public List<Question>Questions { get; set; }
        public Quiz(string quiz_name)
        { 
            Quiz_name = quiz_name;
            Score = 0;
            Questions= new List<Question>();
            Number_of_question = 0;
        }
        public void CreatQuestion(string question_text,List<string>answer_options,string correct_answer)
        {
            Question newquestion=new Question(question_text,answer_options,correct_answer);
            Questions.Add(newquestion);
            Number_of_question=Questions.Count;
        }
        public void TakeQuiz()
        {
            int CorrectCount = 0;
            for(int i=0;i<Questions.Count;i++)
            {
                Console.WriteLine(Questions[i].Question_text);
                for(int j = 0; j < Questions[i].Answer_options.Count;j++)
                {
                    Console.WriteLine(Questions[i].Answer_options[j]);
                }
                Console.WriteLine("enter your ansewr");
                string useranswer=Console.ReadLine();
                if (useranswer == Questions[i].Correct_answer)
                {  CorrectCount++; }
            }
            Score = (CorrectCount * 100.0) / Questions.Count;
            Console.WriteLine("yuor score = "+ Score);
        }
    }
    class Question
    {
        public string Question_text {  get; set; }
        public List<string> Answer_options { get; set; }
        public string Correct_answer {  get; set; }
        public Question(string question_text,List<string> answer_options, string correct_answer)
        {
            Question_text = question_text;
            Answer_options = answer_options;
            Correct_answer = correct_answer;
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            User user = new User("Ahmed", "123456", "ahmed@gmail.com");
            Quiz quiz1 = new Quiz("quiz c#");
            List<string> option1 = new List<string> { "1.c#", "2.java", "3.c++" };
            quiz1.CreatQuestion("what language is used in the program?", option1, "1");
            quiz1.TakeQuiz();
            List<Quiz>userquizzes=new List<Quiz>();
            userquizzes .Add(quiz1);
            user.ViowScores(userquizzes);

            Console.ReadLine();
        }
    }
}

