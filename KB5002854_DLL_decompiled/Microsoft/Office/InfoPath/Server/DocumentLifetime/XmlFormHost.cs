using System;
using System.AddIn.Contract;
using System.AddIn.Contract.Automation;
using System.Collections;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class XmlFormHost : XmlForm, IRemoteObjectContract, IContract
{
	private WeakReference _document;

	private FormTemplate _solutionOM;

	private DataConnectionCollectionHost _dataAdapters;

	private ErrorBoardPublic _errorBoardPublic;

	private DataSourceCollectionHost _dataObjects;

	private ViewInfoCollectionHost _viewCollection;

	private ViewHost _currentView;

	private ServerInfoHost _serverInfo;

	private UserHost _user;

	private EnvironmentHost _environment;

	internal Document Document => (Document)_document.Target;

	internal Document MainDocument => Document;

	public override bool Dirty
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override string UserRole
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override bool ReadOnly => false;

	public override bool New => Document.New;

	public override string Uri
	{
		get
		{
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "Uri");
			string text = Document.SaveLocation;
			if (string.IsNullOrEmpty(text))
			{
				text = Document.XmlLocation;
				if (string.IsNullOrEmpty(text))
				{
					return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NewForm);
				}
			}
			else
			{
				string absolutePath = new Uri(text).AbsolutePath;
				if (string.IsNullOrEmpty(Path.GetFileName(absolutePath)))
				{
					return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NewForm);
				}
			}
			return text;
		}
	}

	public override bool Signed
	{
		get
		{
			if (Document.Signatures.SignatureItems.Count <= 0)
			{
				return false;
			}
			return true;
		}
	}

	public override FormTemplate Template
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "Template");
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				if (_solutionOM == null)
				{
					_solutionOM = (FormTemplate)(object)new FormTemplateHost(Document);
				}
			});
			return _solutionOM;
		}
	}

	public override FormErrorCollection Errors
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "Errors");
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				if (_errorBoardPublic == null)
				{
					_errorBoardPublic = new ErrorBoardPublic(Document.ErrorBoard);
				}
			});
			return (FormErrorCollection)(object)_errorBoardPublic;
		}
	}

	public override XmlNamespaceManager NamespaceManager
	{
		get
		{
			XmlNamespaceManager namespaceManager = null;
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				namespaceManager = Document.UserNamespaceManager;
			});
			return namespaceManager;
		}
	}

	public override bool Recovered
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string XmlLang
	{
		get
		{
			XPathNavigator xPathNavigator = Document.MainXml.CreateNavigator();
			xPathNavigator.MoveToChild(XPathNodeType.Element);
			return xPathNavigator.XmlLang;
		}
		set
		{
			XPathNavigator xPathNavigator = Document.MainXml.CreateNavigator();
			xPathNavigator.MoveToChild(XPathNodeType.Element);
			string namespaceURI = xPathNavigator.LookupNamespace("xml");
			if (string.IsNullOrEmpty(xPathNavigator.XmlLang))
			{
				xPathNavigator.CreateAttribute("xml", "lang", namespaceURI, value);
			}
			else if (xPathNavigator.XmlLang != value)
			{
				xPathNavigator.MoveToAttribute("lang", namespaceURI);
				xPathNavigator.SetValue(value);
			}
		}
	}

	public override string HostName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool Hosted
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override object Host
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override ViewInfoCollection ViewInfos
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "ViewInfos");
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				if (_viewCollection == null)
				{
					_viewCollection = new ViewInfoCollectionHost(Document);
				}
			});
			return (ViewInfoCollection)(object)_viewCollection;
		}
	}

	public override View CurrentView
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "CurrentView");
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				if (_currentView == null)
				{
					_currentView = new ViewHost(Document, this);
				}
			});
			return (View)(object)_currentView;
		}
	}

	public override TaskPaneCollection TaskPanes
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SignedDataBlockCollection SignedDataBlocks
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			throw new NotImplementedException();
		}
	}

	public override DataSourceCollection DataSources
	{
		get
		{
			EnsureDataObjects();
			return (DataSourceCollection)(object)_dataObjects;
		}
	}

	public override DataConnectionCollection DataConnections
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "DataConnections");
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				EnsureDataAdapters();
			});
			return (DataConnectionCollection)(object)_dataAdapters;
		}
	}

	public override DataConnection QueryDataConnection
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "QueryDataConnection");
			DataConnection dataAdapter = null;
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				EnsureDataAdapters();
				DataAdapter defaultQueryAdapter = Document.GetDefaultQueryAdapter();
				if (defaultQueryAdapter != null)
				{
					dataAdapter = _dataAdapters.WrapAdapter(defaultQueryAdapter);
				}
			});
			return dataAdapter;
		}
	}

	public override DataSource MainDataSource
	{
		get
		{
			OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
			{
				EnsureDataObjects();
			});
			return ((DataSourceCollection)_dataObjects)[0];
		}
	}

	public override Permission Permission
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override IDictionary FormState => GlobalStorage.GetItem<IDictionary>(GlobalItems.FormState);

	public override object Extension
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override ServerInfo ServerInfo
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "ServerInfo");
			if (_serverInfo == null)
			{
				_serverInfo = new ServerInfoHost();
			}
			return (ServerInfo)(object)_serverInfo;
		}
	}

	public override NetworkState NetworkState
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Environment Environment
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "Environment");
			if (_environment == null)
			{
				_environment = new EnvironmentHost();
			}
			return (Environment)(object)_environment;
		}
	}

	public override User User
	{
		get
		{
			EnsureDocumentIsNotHostRestricted(Document);
			Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorProperty, "User");
			if (_user == null)
			{
				_user = new UserHost();
			}
			return (User)(object)_user;
		}
	}

	internal XmlFormHost(Document document)
	{
		_document = new WeakReference(document);
		document.XmlFormHost = this;
	}

	internal static void EnsureDocumentIsNotHostRestricted(Document document)
	{
		document.EnsureDocumentIsNotInMode(DocumentMode.HostRestricted, InfoPathResourceManager.Ids.OMOperationNotAllowedByHostPage);
	}

	public IRemoteTypeContract GetRemoteType()
	{
		throw new NotImplementedException();
	}

	public IContract QueryContract(string contractIdentifier)
	{
		throw new NotImplementedException();
	}

	public int GetRemoteHashCode()
	{
		throw new NotImplementedException();
	}

	public bool RemoteEquals(IContract contract)
	{
		throw new NotImplementedException();
	}

	public string RemoteToString()
	{
		throw new NotImplementedException();
	}

	public RemoteArgument RemoteCast(string canonicalName)
	{
		throw new NotImplementedException();
	}

	public static int LockService()
	{
		throw new NotImplementedException();
	}

	public void ReleaseLock(int cookie)
	{
		throw new NotImplementedException();
	}

	public static void ReleaseAllLocks()
	{
		throw new NotImplementedException();
	}

	public int AcquireLifetimeToken()
	{
		throw new NotImplementedException();
	}

	public void RevokeLifetimeToken(int token)
	{
		throw new NotImplementedException();
	}

	public override void Save()
	{
		throw new NotImplementedException();
	}

	public override void SaveAs(string fileUrl)
	{
		throw new NotImplementedException();
	}

	public override void Close()
	{
		throw new NotImplementedException();
	}

	public override object GetWorkflowTasks()
	{
		throw new NotImplementedException();
	}

	public override object GetWorkflowTemplates()
	{
		throw new NotImplementedException();
	}

	public override void Submit()
	{
		Document.EnsureDocumentIsNotInMode(DocumentMode.VersionUpgrade, InfoPathResourceManager.Ids.VersionUpgradeOMErrorMethod, "Submit");
		Document.EnsureDocumentIsNotInMode(DocumentMode.OnLoadEvent, InfoPathResourceManager.Ids.DataAdapterSubmitOnLoadError, "Submit");
		Document.EnsureDocumentIsNotInMode(DocumentMode.InSubmit, InfoPathResourceManager.Ids.CodeSubmitReentrancy);
		OMSecurityContext.ExecuteOMCall(Document, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			Document.ExecuteDefaultSubmitAction();
		});
	}

	public override void MergeForm(XPathNavigator target)
	{
		throw new NotImplementedException();
	}

	public override void MergeForm(string fileUrl)
	{
		throw new NotImplementedException();
	}

	public override void Print()
	{
		throw new NotImplementedException();
	}

	public override void Print(bool showPrintDialog)
	{
		throw new NotImplementedException();
	}

	public override void SetSaveAsDialogLocation(string pathname)
	{
		throw new NotImplementedException();
	}

	public override void SetSaveAsDialogFilename(string filename)
	{
		throw new NotImplementedException();
	}

	public override void NotifyHost(string notification)
	{
		EnsureDocumentIsNotHostRestricted(Document);
		OMSecurityContext.ExecuteOMCall(Document, SecurityLevel.Domain, delegate
		{
			Document.NotifyHost(notification);
		});
	}

	private void EnsureDataAdapters()
	{
		OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
		{
			if (_dataAdapters == null)
			{
				_dataAdapters = new DataConnectionCollectionHost(Document.DataAdapters);
			}
		});
	}

	private void EnsureDataObjects()
	{
		OMSecurityContext.ExecuteOMCall(Document.Solution, SecurityLevel.Domain, delegate
		{
			EnsureDataAdapters();
			if (_dataObjects == null)
			{
				_dataObjects = new DataSourceCollectionHost(Document.DataObjects, _dataAdapters);
			}
		});
	}
}
