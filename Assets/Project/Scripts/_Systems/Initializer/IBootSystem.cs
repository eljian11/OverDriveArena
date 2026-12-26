/*
 * IBootSystem
 * -----------
 * Purpose: Contract for any core system that needs to initialize during app boot.
 * Usage:   Implemented by MonoBehaviour managers or adapter wrappers plugged into
 *          Bootstrapper so new systems can be added without modifying Bootstrapper.
 */

using System.Threading;
using System.Threading.Tasks;

namespace Project.Scripts._Systems.Initializer
{
    public interface IBootSystem
    {
        string SystemName { get; }
        int InitializationOrder { get; }
        Task InitializeAsync(CancellationToken cancellationToken);
    }
}