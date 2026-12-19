namespace CiDemo;

// ქულების მიხედვით შეფასების დათვლა
public class GradeService
{
    public double Average(IEnumerable<int> scores)
    {
        var list = scores.ToList();
        if (list.Count == 0)
            throw new ArgumentException("ქულების სია ცარიელია");

        return list.Average();
    }

    public string GetGrade(int score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentOutOfRangeException(nameof(score), "ქულა უნდა იყოს 0-დან 100-მდე");

        return score switch
        {
            >= 91 => "A",
            >= 81 => "B",
            >= 71 => "C",
            >= 61 => "D",
            >= 51 => "E",
            _ => "F"
        };
    }
}
