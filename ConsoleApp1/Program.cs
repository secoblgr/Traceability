using NLog;
using System.Diagnostics;


// log için servisimizi çagırdık.
Logger logger = LogManager.GetCurrentClassLogger();

//işlemlerimizi takip edebilmemiz için  bir correlation id oluşturduk ve bunu guid olarak atadık.
Trace.CorrelationManager.ActivityId = Guid.NewGuid();

Work1();

void Work1()
{
    Console.WriteLine("Work 1 Executed !");
    logger.Debug("Work 1 Executed");
    Work2();
}

void Work2()
{
    Console.WriteLine("Work 2 Executed !");
    logger.Debug("Work 2 Executed");
    Work3();
}
void Work3()
{
    Console.WriteLine("Work 3 Executed !");
    logger.Debug("Work 3 Executed");
}