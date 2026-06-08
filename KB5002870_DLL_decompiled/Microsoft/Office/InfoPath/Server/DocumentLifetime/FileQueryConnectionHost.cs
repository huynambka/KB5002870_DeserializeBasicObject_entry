using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class FileQueryConnectionHost : FileQueryConnection
{
	private DataAdapterXmlFile _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override string FileLocation
	{
		get
		{
			string fileUrl = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				fileUrl = _dataAdapter.FileUrl;
			});
			if (fileUrl == null)
			{
				return string.Empty;
			}
			return fileUrl;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				_dataAdapter.FileUrl = value;
			});
		}
	}

	internal FileQueryConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterXmlFile)dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override void Execute(XPathNavigator output)
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute(XPathNavigatorHost.UnWrap(output));
		});
	}
}
