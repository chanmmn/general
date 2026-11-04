using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DoFactory.GangOfFour.Factory.RealWorld
{
    /// <summary>
    /// MainApp startup class for Real-World
    /// Factory Method Design Pattern — parallelized version.
    /// </summary>
    class MainApp
    {
        /// <summary>
        /// Entry point into console application.
        /// </summary>
        static void Main()
        {
            // Documents are created first (cheap), then their pages are
            // built in parallel via CreatePages() instead of inside the
            // constructor, so the Factory Method work can run concurrently
            // across multiple threads.
            Document[] documents = new Document[]
            {
                new Resume(),
                new Report()
            };

            Parallel.ForEach(documents, document =>
            {
                document.CreatePages();
            });

            // Display document pages (sequential, deterministic output)
            foreach (Document document in documents)
            {
                Console.WriteLine("\n" + document.GetType().Name + "--");
                foreach (Page page in document.Pages)
                {
                    Console.WriteLine(" " + page.GetType().Name);
                }
            }

            // Wait for user
            Console.Read();
        }
    }

    // "Product"

    abstract class Page
    {
    }

    // "ConcreteProduct"

    class SkillsPage : Page
    {
    }

    // "ConcreteProduct"

    class EducationPage : Page
    {
    }

    // "ConcreteProduct"

    class ExperiencePage : Page
    {
    }

    // "ConcreteProduct"

    class IntroductionPage : Page
    {
    }

    // "ConcreteProduct"

    class ResultsPage : Page
    {
    }

    // "ConcreteProduct"

    class ConclusionPage : Page
    {
    }

    // "ConcreteProduct"

    class SummaryPage : Page
    {
    }

    // "ConcreteProduct"

    class BibliographyPage : Page
    {
    }

    // "Creator"

    abstract class Document
    {
        // ConcurrentBag replaces ArrayList so pages can be safely added
        // from multiple threads when CreatePages() runs in parallel.
        private readonly ConcurrentBag<Page> pages = new ConcurrentBag<Page>();

        public IReadOnlyCollection<Page> Pages
        {
            get { return pages; }
        }

        protected void AddPage(Page page)
        {
            pages.Add(page);
        }

        // Factory Method
        public abstract void CreatePages();
    }

    // "ConcreteCreator"

    class Resume : Document
    {
        // Factory Method implementation.
        // Each page is created on its own task so construction of a
        // single document's pages can also proceed concurrently.
        public override void CreatePages()
        {
            Parallel.Invoke(
                () => AddPage(new SkillsPage()),
                () => AddPage(new EducationPage()),
                () => AddPage(new ExperiencePage())
            );
        }
    }

    // "ConcreteCreator"

    class Report : Document
    {
        // Factory Method implementation.
        public override void CreatePages()
        {
            Parallel.Invoke(
                () => AddPage(new IntroductionPage()),
                () => AddPage(new ResultsPage()),
                () => AddPage(new ConclusionPage()),
                () => AddPage(new SummaryPage()),
                () => AddPage(new BibliographyPage())
            );
        }
    }
}
