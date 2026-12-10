
using UnityEngine;

public class OutCode
{
    public bool u, d, l, r;

    // Constructor using a Vector2 point
    public OutCode(Vector2 point)
    {
        u = point.y > 1;
        d = point.y < -1;
        l = point.x < -1;
        r = point.x > 1;
    }

    // Constructor using four Boolean values
    public OutCode(bool u, bool d, bool l, bool r)
    {
        this.u = u;
        this.d = d;
        this.l = l;
        this.r = r;
    }

    public OutCode()
    {
        u = false;
        d = false;
        l = false;
        r = false;
    }

    // Display the outcode
    public void Display()
    {
        Debug.Log("U: " + u +
                  " D: " + d +
                  " L: " + l +
                  " R: " + r);
    }

    // Logical AND operator
    public static OutCode operator *(OutCode a, OutCode b)
    {
        return new OutCode(
            a.u && b.u,
            a.d && b.d,
            a.l && b.l,
            a.r && b.r
        );
    }

    // Logical OR operator
    public static OutCode operator +(OutCode a, OutCode b)
    {
        return new OutCode(
            a.u || b.u,
            a.d || b.d,
            a.l || b.l,
            a.r || b.r
        );  
    }

    // Equality operator
    public static bool operator ==(OutCode a, OutCode b)
    {

        return a.u == b.u &&
               a.d == b.d &&
               a.l == b.l &&
               a.r == b.r;
    }

    // Inequality operator
    public static bool operator !=(OutCode a, OutCode b)
    {
        return !(a == b);
    }




    // Override Equals and GetHashCode for proper comparison written by ChatGPT reccommended to get rid of a warning in the console I did not write this
    public override bool Equals(object obj)
    {
        return obj is OutCode other && this == other;
    }

    public override int GetHashCode()
    {
        return (u, d, l, r).GetHashCode();
    }
}
