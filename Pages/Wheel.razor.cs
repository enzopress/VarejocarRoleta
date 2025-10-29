using System.Diagnostics;
using VarejocarRoleta.Model;

namespace VarejocarRoleta.Pages;

public partial class Wheel
{
    public readonly WheelNumber[] WheelNumbers =
    {
    new WheelNumber(0, WheelNumberColourEnum.Amarelo),
    new WheelNumber(1, WheelNumberColourEnum.Vermelho),
    new WheelNumber(2, WheelNumberColourEnum.Preto),
    new WheelNumber(3, WheelNumberColourEnum.Branco),
    new WheelNumber(4, WheelNumberColourEnum.Amarelo),
    new WheelNumber(5, WheelNumberColourEnum.Vermelho),
    new WheelNumber(6, WheelNumberColourEnum.Preto),
    new WheelNumber(7, WheelNumberColourEnum.Branco)
};
    public enum WheelNumberColourEnum
    {
        Amarelo,
        Vermelho,
        Preto,
        Branco
    }
    public int CurrentNumberIndex { get; protected set; }

    public WheelNumber WinningNumber { get; protected set; }

    public WheelNumberColourEnum? Colour { get; set; }

    public bool Running { get; protected set; }

    public event Func<Task> OnStartAsync;

    public event Func<Task> OnFinishAsync;

    public event Func<Task> OnNumberChangedAsync;

    public async Task RollTheBallAsync()
    {
        WinningNumber = null;
        Running = true;

        if (OnStartAsync != null)
        {
            await OnStartAsync.Invoke();
        }

        var running = true;
        var random = new Random();
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        var lengthOfSpin = new TimeSpan(0, 0, random.Next(5, 15));

        random = new Random();
        var speed = new TimeSpan(random.Next(30000, 40000));

        while (running)
        {
            CurrentNumberIndex += 1;

            if (CurrentNumberIndex > WheelNumbers.GetUpperBound(0))
            {
                CurrentNumberIndex = 0;
            }
            if (OnNumberChangedAsync != null)
            {
                await OnNumberChangedAsync.Invoke();
            }

            await Task.Delay(speed);

            if (stopwatch.Elapsed.TotalSeconds > lengthOfSpin.TotalSeconds - 5)
            {
                random = new Random();
                speed = new TimeSpan(random.Next(100000, 200000));
            }
            if (stopwatch.Elapsed.TotalSeconds > lengthOfSpin.TotalSeconds - 2)
            {
                random = new Random();
                speed = new TimeSpan(random.Next(500000, 700000));
            }
            if (stopwatch.Elapsed.TotalSeconds > lengthOfSpin.TotalSeconds)
            {
                running = false;
            }
        }

        WinningNumber = WheelNumbers[CurrentNumberIndex];

        Running = false;

        if (OnFinishAsync != null)
        {
            await OnFinishAsync.Invoke();
        }
    }
}