
using UnityEngine;

public class OutCode
{
    public bool u;
    public bool d;
    public bool l;
    public bool r;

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

    // Equality operator // Written by AI
    public static bool operator ==(OutCode a, OutCode b)
    {
        if (ReferenceEquals(a, b)) 
            return true;

        if (a is null || b is null)
            return false;

        return a.u == b.u &&
               a.d == b.d &&
               a.l == b.l &&
               a.r == b.r;
    }

    // Inequality operator // Written by AI
    public static bool operator !=(OutCode a, OutCode b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is OutCode other && this == other;
    }

    public override int GetHashCode()
    {
        return (u, d, l, r).GetHashCode();
    }
}
