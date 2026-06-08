using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class FileSubmitConnectionHost : FileSubmitConnection
{
	private DataAdapterSharePointDav _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override string FolderUrl
	{
		get
		{
			string folderUrl = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				Uri folderUri = _dataAdapter.FolderUri;
				if (folderUri != null)
				{
					folderUrl = folderUri.ToString();
				}
			});
			if (folderUrl == null)
			{
				return string.Empty;
			}
			return folderUrl;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				_dataAdapter.FolderUri = new Uri(value);
			});
		}
	}

	public override XPathTypedValue Filename
	{
		get
		{
			XPathTypedValue fileName = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				fileName = _dataAdapter.FileName;
			});
			return fileName;
		}
	}

	internal FileSubmitConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterSharePointDav)dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override void Execute(XPathNavigator input)
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute(XPathNavigatorHost.UnWrap(input));
		});
	}
}
