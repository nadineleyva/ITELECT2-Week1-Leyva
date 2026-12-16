class AssignmentTask
{
    public string Title { get; }
    public int MaxScore { get; }
    public int EarnedScore { get; private set; }
    public bool IsSubmitted { get; private set; }

    public AssignmentTask(string title, int maxScore)
    {
        Title = title;
        MaxScore = maxScore;
        EarnedScore = 0;
        IsSubmitted = false;
    }

    public bool Submit(int score)
    {
        if (IsSubmitted || score < 0 || score > MaxScore)
        {
            return false;
        }

        EarnedScore = score;
        IsSubmitted = true;
        return true;
    }

    public bool AddBonus(int bonusPoints)
    {
        if (IsSubmitted || bonusPoints <= 0)
        {
            return false;
        }

        EarnedScore += bonusPoints;
        return true;
    }
}