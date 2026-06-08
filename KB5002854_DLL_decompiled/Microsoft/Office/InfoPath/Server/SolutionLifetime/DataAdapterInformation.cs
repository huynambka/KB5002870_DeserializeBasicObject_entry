using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class DataAdapterInformation : IDataAdapterInformation
{
	private string _adapterName;

	private DataAdapterKind _adapterKind;

	private Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType _adapterType;

	private bool _isDlc;

	private string _udcLocation;

	public string Name => _adapterName;

	public DataAdapterKind Kind => _adapterKind;

	public bool IsDcl => _isDlc;

	public string UdcLocation => _udcLocation;

	public string SubmitErrorMessage => string.Empty;

	public string DisplayValue => string.Empty;

	internal Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType AdapterType => _adapterType;

	internal DataAdapterInformation(string adapterName, DataAdapterKind adapterKind)
	{
		_adapterName = adapterName;
		_adapterKind = adapterKind;
		_udcLocation = string.Empty;
	}

	internal DataAdapterInformation(DataAdapter adapter, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType adapterType)
	{
		_adapterName = adapter.Name;
		_adapterKind = adapter.Kind;
		_adapterType = adapterType;
		_isDlc = adapter.IsDcl;
		_udcLocation = adapter.UdcLocation;
	}

	internal DataAdapterInformation(string adapterName, DataAdapterKind adapterKind, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType adapterType)
	{
		_adapterName = adapterName;
		_adapterKind = adapterKind;
		_adapterType = adapterType;
		_udcLocation = string.Empty;
	}
}
