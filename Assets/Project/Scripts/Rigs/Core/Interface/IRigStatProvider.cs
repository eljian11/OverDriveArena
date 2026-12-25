/*
 * IRigStatProvider
 * ----------------
 * Purpose: Contract for anything that supplies runtime rig stats.
 * Usage:   Implemented by RigContext (or a dedicated aggregator) so Simulation,
 *          UI, and Combat systems can read the final combined RigStatBlock
 *          without needing direct references to every chassis or module.
 */

using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core.Model;

namespace Project.Scripts.Rigs.Core.Interface
{
    public interface IRigStatProvider
    {
        RigStatBlock CurrentStats { get; }
        RigStatBlock RecalculateStats();
    }
}