using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Game
{
    public interface IRepository
    {
        UniTask<bool> Save(string version,JObject data, CancellationToken ct = default);

        UniTask<(bool, JObject)> Load(string version, CancellationToken ct = default);
    }
}