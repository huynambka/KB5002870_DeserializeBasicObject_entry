namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal interface IComResource<TInterface>
{
	string DllFileName { get; }

	string Iid { get; }

	string ClassId { get; }

	string InterfaceName { get; }

	TInterface Load(string path);

	void Init(TInterface instance);
}
