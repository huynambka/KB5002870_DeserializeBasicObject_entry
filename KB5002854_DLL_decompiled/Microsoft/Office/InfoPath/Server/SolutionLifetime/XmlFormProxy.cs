using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlFormProxy : XmlForm
{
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

	public override bool ReadOnly => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).ReadOnly;

	public override bool New => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).New;

	public override string Uri => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Uri;

	public override bool Signed => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Signed;

	public override FormTemplate Template => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Template;

	public override FormErrorCollection Errors => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Errors;

	public override XmlNamespaceManager NamespaceManager => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).NamespaceManager;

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
			return GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).XmlLang;
		}
		set
		{
			GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).XmlLang = value;
		}
	}

	public override ViewInfoCollection ViewInfos => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).ViewInfos;

	public override View CurrentView => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).CurrentView;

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
			throw new NotImplementedException();
		}
	}

	public override DataSourceCollection DataSources => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).DataSources;

	public override DataConnectionCollection DataConnections => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).DataConnections;

	public override DataConnection QueryDataConnection => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).QueryDataConnection;

	public override DataSource MainDataSource => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).MainDataSource;

	public override Permission Permission
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override IDictionary FormState => GlobalStorage.GetItem<IDictionary>(GlobalItems.FormState);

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

	public override object Extension
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override ServerInfo ServerInfo => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).ServerInfo;

	public override User User => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).User;

	public override Environment Environment => GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Environment;

	public override NetworkState NetworkState
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal XmlFormProxy()
	{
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
		GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).Submit();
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
		GlobalStorage.GetItem<XmlForm>(GlobalItems.XmlForm).NotifyHost(notification);
	}
}
