using System;
using System.Globalization;

namespace DateCalculations
{


    internal class InputData
    {
        public DateTime Date { get; set; }
        public string Operation { get; set; }
        public string Unit { get; set; }
        public int NoOfUnits { get; set; }
    }
    internal class DateModifierApp
    {
        private const string DateFormat = "dd/MM/yyyy";
        private const string Months = "months";
        private const string Days = "days";
        private const string Add = "add";
        private const string Minus = "minus";

        public void Run()
        {
            var data = InitialiseData();
            var result = ModifyDate(data);
            Console.WriteLine("Final Date: " + result.ToString(DateFormat));
        }

        private InputData InitialiseData()
        {
            var inputData = new InputData();
            inputData.Date = GetDate();
            inputData.Operation = GetOperation();
            inputData.Unit = GetUnit();
            inputData.NoOfUnits = GetNoOfUnits(inputData.Unit);
            return inputData;

        }

        private DateTime GetDate()
        {
            Console.WriteLine($"Enter a date {DateFormat}: ");
            var input = Console.ReadLine();
            DateTime date;

            while (!DateTime.TryParseExact(input, DateFormat, null, DateTimeStyles.None, out date))
            {
                Console.WriteLine($"Invalid format. Try again {DateFormat}: ");
                input = Console.ReadLine();
            }

            return date;
        }

        private string GetOperation()
        {
            Console.WriteLine($"Do you want to {Add} or {Minus}? ");
            var operation = Console.ReadLine().ToLower();

            while (operation != Add && operation != Minus)
            {
                Console.WriteLine($"Invalid choice. Enter '{Add}' or '{Minus}': ");
                operation = Console.ReadLine().ToLower();
            }

            return operation;
        }

        private string GetUnit()
        {
            Console.WriteLine($"{Days} or {Months}?: ");
            var unit = Console.ReadLine().ToLower();

            while (unit != Days && unit != Months)
            {
                Console.WriteLine($"Invalid choice. Enter '{Days}' or '{Months}': ");
                unit = Console.ReadLine().ToLower();
            }

            return unit;
        }

        private int GetNoOfUnits(string unit)
        {
            Console.WriteLine($"How many {unit}? ");
            var input = Console.ReadLine();
            int value;

            while (!int.TryParse(input, out value) || value < 0)
            {
                Console.WriteLine($"Invalid number. Enter a positive number of {unit}: ");
                input = Console.ReadLine();
            }

            return value;
        }

        private DateTime ModifyDate(InputData data)
        {
            if (data.Operation == Minus)
                data.NoOfUnits = -data.NoOfUnits;

            if (data.Unit == Days)
                return data.Date.AddDays(data.NoOfUnits);
            else
                return data.Date.AddMonths(data.NoOfUnits);
        }
    }
}
