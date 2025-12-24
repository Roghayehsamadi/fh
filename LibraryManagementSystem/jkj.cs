using System;
using System.Collections.Generic;
using LibraryManagementSystem;

namespace LibraryManagementSystem
{
    class Program
    {
        static List<Member> members = new List<Member>();
        static List<Book> books = new List<Book>();
        static List<Loan> loans = new List<Loan>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("------ سیستم مدیریت کتابخانه ------");
                Console.WriteLine("1. ثبت عضو");
                Console.WriteLine("2. ثبت کتاب");
                Console.WriteLine("3. ثبت امانت کتاب");
                Console.WriteLine("0. خروج");
                Console.Write("انتخاب کنید: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        RegisterMember();
                        break;

                    case "2":
                        RegisterBook();
                        break;

                    case "3":
                        RegisterLoan();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("❌ گزینه نامعتبر");
                        break;
                }
            }
        }

        static void RegisterMember()
        {
            Console.Write("نام عضو را وارد کنید: ");
            string name = Console.ReadLine();

            Member member = new Member
            {
                Id = members.Count + 1,
                FullName = name
            };

            members.Add(member);
            Console.WriteLine("✅ عضو با موفقیت ثبت شد");
        }

        static void RegisterBook()
        {
            Console.Write("نام کتاب را وارد کنید: ");
            string title = Console.ReadLine();

            Book book = new Book
            {
                Id = books.Count + 1,
                Title = title
            };

            books.Add(book);
            Console.WriteLine("✅ کتاب با موفقیت ثبت شد");
        }

        static void RegisterLoan()
        {
            Console.Write("کد عضو: ");
            int memberId = int.Parse(Console.ReadLine());

            Console.Write("کد کتاب: ");
            int bookId = int.Parse(Console.ReadLine());

            Member member = members.Find(m => m.Id == memberId);
            Book book = books.Find(b => b.Id == bookId);

            if (member == null || book == null)
            {
                Console.WriteLine("❌ عضو یا کتاب پیدا نشد");
                return;
            }

            Loan loan = new Loan
            {
                Id = loans.Count + 1,
                Member = member,
                Book = book
            };

            loans.Add(loan);
            Console.WriteLine("✅ امانت کتاب ثبت شد");
        }
    }
}