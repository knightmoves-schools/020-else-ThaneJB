namespace knightmoves;
public class Awarder
{
    // Add your code here
    public string CalculateAward(int points){
        if (points > 99){
            return "First Place";
        }
        else if (points > 49 && points < 100){
            return "Second Place";
        }
            return "Participation Award";
    }
}
