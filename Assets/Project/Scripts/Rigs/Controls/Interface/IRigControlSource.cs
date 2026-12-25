/*
 * IRigControlSource
 * -----------------
 * Purpose: Input abstraction for driving a rig.
 * Usage:   Implemented by PlayerRigInputControl (touch joystick/editor input)
 *          or future AI controllers. RigController polls SampleCommand() each tick
 *          without caring whether a human or AI is behind the wheel.
 */

using Project.Scripts.Rigs.Controls.Model;

namespace Project.Scripts.Rigs.Controls.Interface
{
    public interface IRigControlSource
    {
        RigControlCommand SampleCommand();
    }
}