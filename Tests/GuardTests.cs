using Microsoft.Xna.Framework;
using LanternHollow;
using Xunit;

namespace LanternHollow.Tests;

public class GuardTests
{
    [Fact]
    public void Patrol_Stays_In_WalkArea_And_Turns_At_Both_Ends()
    {
        // Walk area about 200 px wide, guard feet on the top edge.
        var walkArea = new Rectangle(100, 400, 200, 10);
        var guard = new Guard(walkArea);

        bool touchedLeft = false;
        bool touchedRight = false;

        float dt = 1f / 60f;
        for (int i = 0; i < 600; i++)
        {
            guard.Update(dt);

            // Bounds must never leave the walk area.
            Assert.True(guard.Bounds.Left >= walkArea.Left);
            Assert.True(guard.Bounds.Right <= walkArea.Right);
            Assert.Equal(walkArea.Top, guard.Bounds.Bottom);

            if (guard.Bounds.Left == walkArea.Left)
            {
                touchedLeft = true;
            }
            if (guard.Bounds.Right == walkArea.Right)
            {
                touchedRight = true;
            }
        }

        Assert.True(touchedLeft);
        Assert.True(touchedRight);
    }
}