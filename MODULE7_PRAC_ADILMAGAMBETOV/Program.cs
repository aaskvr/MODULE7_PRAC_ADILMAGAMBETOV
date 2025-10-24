using System;
using System.Collections.Generic;

namespace MODULE7_PRAC_ADILMAGAMBETOV
{
    interface ICommand
    {
        void Execute();
        void Undo();
    }

    class Light
    {
        public void On() => Console.WriteLine("Свет включен");
        public void Off() => Console.WriteLine("Свет выключен");
    }

    class LightOnCommand : ICommand
    {
        private Light light;
        public LightOnCommand(Light l) => light = l;
        public void Execute() => light.On();
        public void Undo() => light.Off();
    }

    class LightOffCommand : ICommand
    {
        private Light light;
        public LightOffCommand(Light l) => light = l;
        public void Execute() => light.Off();
        public void Undo() => light.On();
    }

    class RemoteControl
    {
        ICommand? command;
        public void SetCommand(ICommand c) => command = c;
        public void PressButton() => command?.Execute();
        public void PressUndo() => command?.Undo();
    }

    class CommandPattern
    {
        public static void Run()
        {
            Console.WriteLine("\n Паттерн Command ");
            Light light = new();
            RemoteControl remote = new();

            ICommand lightOn = new LightOnCommand(light);
            ICommand lightOff = new LightOffCommand(light);

            remote.SetCommand(lightOn);
            remote.PressButton();

            remote.SetCommand(lightOff);
            remote.PressButton();

            remote.PressUndo();
        }
    }

    abstract class Report
    {
        public void CreateReport()
        {
            CollectData();
            AnalyzeData();
            FormatReport();
            PrintReport();
        }

        protected abstract void CollectData();
        protected abstract void AnalyzeData();
        protected abstract void FormatReport();
        protected virtual void PrintReport() => Console.WriteLine("Печать отчета...");
    }

    class SalesReport : Report
    {
        protected override void CollectData() => Console.WriteLine("Сбор данных о продажах");
        protected override void AnalyzeData() => Console.WriteLine("Анализ данных о продажах");
        protected override void FormatReport() => Console.WriteLine("Форматирование отчета о продажах");
    }

    class FinanceReport : Report
    {
        protected override void CollectData() => Console.WriteLine("Сбор финансовых данных");
        protected override void AnalyzeData() => Console.WriteLine("Анализ финансовых данных");
        protected override void FormatReport() => Console.WriteLine("Форматирование финансового отчета");
    }

    class TemplateMethodPattern
    {
        public static void Run()
        {
            Console.WriteLine("\n Паттерн Template Method");
            Report sales = new SalesReport();
            sales.CreateReport();

            Console.WriteLine();

            Report finance = new FinanceReport();
            finance.CreateReport();
        }
    }

    interface IMediator
    {
        void SendMessage(string msg, Colleague sender);
        void Register(Colleague colleague);
    }

    abstract class Colleague
    {
        protected IMediator mediator;
        protected string name;
        public Colleague(IMediator m, string n)
        {
            mediator = m;
            name = n;
        }

        public abstract void Receive(string msg);
        public void Send(string msg) => mediator.SendMessage(msg, this);
    }

    class ChatMediator : IMediator
    {
        private readonly List<Colleague> users = new();

        public void Register(Colleague c)
        {
            if (!users.Contains(c))
                users.Add(c);
        }

        public void SendMessage(string msg, Colleague sender)
        {
            foreach (var u in users)
            {
                if (u != sender)
                    u.Receive($"{senderName(sender)}: {msg}");
            }
        }

        private string senderName(Colleague sender) => sender.GetType().GetProperty("Name")?.GetValue(sender)?.ToString() ?? "Неизвестный";
    }

    class User : Colleague
    {
        public string Name => name;
        public User(IMediator m, string n) : base(m, n) { }
        public override void Receive(string msg) => Console.WriteLine($"{name} получил сообщение — {msg}");
    }

    class MediatorPattern
    {
        public static void Run()
        {
            Console.WriteLine("\n Паттерн Mediator ");
            ChatMediator chat = new();

            Colleague askar = new User(chat, "Аскар");
            Colleague ruslan = new User(chat, "Руслан");
            Colleague timur = new User(chat, "Тимур");

            chat.Register(askar);
            chat.Register(ruslan);
            chat.Register(timur);

            askar.Send("Салем, парни!");
            ruslan.Send("Здорова!");
            timur.Send("Че, собираемся сегодня?");
        }
    }

    class Program
    {
        static void Main()
        {
            CommandPattern.Run();
            TemplateMethodPattern.Run();
            MediatorPattern.Run();
            Console.WriteLine("\nВсе паттерны успешно выполнены ");
        }
    }
}
