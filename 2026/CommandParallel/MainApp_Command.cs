using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoFactory.GangOfFour.Command.RealWorld
{
    /// <summary>
    /// MainApp startup class for Real-World
    /// Command Design Pattern — parallelized version.
    /// </summary>
    class MainApp
    {
        /// <summary>
        /// Entry point into console application.
        /// </summary>
        static void Main()
        {
            // Each User owns its own Calculator and its own undo/redo
            // command history, so different users are completely
            // independent of one another. That independence - not the
            // command sequence within a single user - is what we
            // parallelize.
            User[] users = new User[]
            {
                new User("Alice"),
                new User("Bob"),
                new User("Carol")
            };

            // Run every user's full compute/undo/redo session concurrently.
            Parallel.ForEach(users, user =>
            {
                user.Compute('+', 100);
                user.Compute('-', 50);
                user.Compute('*', 10);
                user.Compute('/', 2);

                // Undo 4 commands
                user.Undo(4);

                // Redo 3 commands
                user.Redo(3);
            });

            // Wait for user
            Console.Read();
        }
    }

    // "Command"

    abstract class Command
    {
        public abstract void Execute();
        public abstract void UnExecute();
    }

    // "ConcreteCommand"

    class CalculatorCommand : Command
    {
        char @operator;
        int  operand;
        Calculator calculator;

        // Constructor
        public CalculatorCommand(Calculator calculator, 
            char @operator, int operand)
        {
            this.calculator = calculator;
            this.@operator  = @operator;
            this.operand    = operand;
        }

        public char Operator
        {
            set{ @operator = value; }
        }

        public int Operand
        {
            set{ operand = value; }
        }

        public override void Execute()
        {
            calculator.Operation(@operator, operand);
        }
  
        public override void UnExecute()
        {
            calculator.Operation(Undo(@operator), operand);
        }

        // Private helper function
        private char Undo(char @operator)
        {
            char undo;
            switch(@operator)
            {
                case '+': undo = '-'; break;
                case '-': undo = '+'; break;
                case '*': undo = '/'; break;
                case '/': undo = '*'; break;
                default : undo = ' '; break;
            }
            return undo;
        }
    }

    // "Receiver"

    class Calculator
    {
        // Guards Console output so concurrently-running users don't
        // interleave their printed lines.
        private static readonly object consoleLock = new object();

        private int curr = 0;

        public void Operation(char @operator, int operand)
        {
            switch(@operator)
            {
                case '+': curr += operand; break;
                case '-': curr -= operand; break;
                case '*': curr *= operand; break;
                case '/': curr /= operand; break;
            }

            lock (consoleLock)
            {
                Console.WriteLine(
                    "Current value = {0,3} (following {1} {2})", 
                    curr, @operator, operand);
            }
        }
    }

    // "Invoker"

    class User
    {
        // Each User owns an independent Calculator and command history, so
        // concurrent Users never touch each other's state. ArrayList is
        // kept as List<Command> for clarity, but still only ever accessed
        // by the single thread that owns this User instance.
        private string name;
        private Calculator calculator = new Calculator();
        private List<Command> commands = new List<Command>();

        private int current = 0;

        public User(string name)
        {
            this.name = name;
        }

        public void Redo(int levels)
        {
            Console.WriteLine("\n[{0}] ---- Redo {1} levels ", name, levels);
            // Commands within one user's history are inherently sequential
            // - redo/undo order and the running calculator total both
            // depend on previous steps - so this loop stays single-threaded.
            for (int i = 0; i < levels; i++)
            {
                if (current < commands.Count - 1)
                {
                    Command command = commands[current++];
                    command.Execute();
                }
            }
        }

        public void Undo(int levels)
        {
            Console.WriteLine("\n[{0}] ---- Undo {1} levels ", name, levels);
            for (int i = 0; i < levels; i++)
            {
                if (current > 0)
                {
                    Command command = commands[--current];
                    command.UnExecute();
                }
            }
        }

        public void Compute(char @operator, int operand)
        {
            // Create command operation and execute it
            Command command = new CalculatorCommand(
                calculator, @operator, operand);
            command.Execute();

            // Add command to undo list
            commands.Add(command);
            current++;
        }
    }
}
