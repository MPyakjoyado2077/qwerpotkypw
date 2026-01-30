public class Cauge
{
    public int cash { get; set; }
    public Cauge()
    {
        cash = 0;
    }
    public void Increase()
    {
        if (cash < 5)
            cash++;
    }
    public void Decrease()
    {
        if (cash > 0)
            cash--;
    }
    public bool Full()
    {
        if (cash == 5)
        {
            return true;
        }
        else {return false;}
    }
}