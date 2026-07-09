using Top4.Data;
using Top4.Models;

namespace Top4.Services;

public class TrainerManager
{
    private readonly List<Trainer> trainers = new();

    private int currentIndex = 0;

    public Trainer CurrentTrainer => trainers[currentIndex];

    public TrainerManager()
    {
        trainers.Add(TrainerDatabase.Lorelei);
        trainers.Add(TrainerDatabase.Bruno);
        trainers.Add(TrainerDatabase.Agathe);
        trainers.Add(TrainerDatabase.Siegfried);
        trainers.Add(TrainerDatabase.Rot);
    }

    public bool HasNextTrainer()
    {
        return currentIndex < trainers.Count - 1;
    }

    public Trainer NextTrainer()
    {
        if (HasNextTrainer())
            currentIndex++;

        return trainers[currentIndex];
    }

    public void Reset()
    {
        currentIndex = 0;
    }
}