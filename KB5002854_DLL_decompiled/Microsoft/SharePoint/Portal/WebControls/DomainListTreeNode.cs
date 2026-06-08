using System;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DomainListTreeNode : TreeNode
{
	internal enum DomainNodeCheckState
	{
		UnChecked,
		Checked,
		Partial
	}

	private const string kstrAllCheckedImage = "/_layouts/images/CHECKALL.GIF";

	private const string kstrPartialCheckedImage = "/_layouts/images/CHKMRK.GIF";

	private const string kstrUncheckedCheckedImage = "/_layouts/images/UNCHECK.GIF";

	private const string kstrLeafCheckedImage = "/_layouts/images/CHECK2.GIF";

	private DomainNodeCheckState m_checkState;

	private bool m_fExpanded;

	private bool m_fIsExpandable;

	private string m_strChildLDAPFilter = string.Empty;

	private string m_strChildBaseQuery = string.Empty;

	private string m_namingContext = string.Empty;

	private string m_dnsRoot = string.Empty;

	private string m_rootServer = string.Empty;

	private bool m_fIsDomain;

	private string m_domainName = string.Empty;

	private Guid m_objectGUID = Guid.Empty;

	public new bool Checked
	{
		get
		{
			return base.Checked;
		}
		set
		{
			base.Checked = value;
		}
	}

	internal bool IsExpandable
	{
		get
		{
			return m_fIsExpandable;
		}
		set
		{
			m_fIsExpandable = value;
		}
	}

	internal bool IsExpanded
	{
		get
		{
			return m_fExpanded;
		}
		set
		{
			m_fExpanded = value;
		}
	}

	internal string namingContext
	{
		get
		{
			return m_namingContext;
		}
		set
		{
			m_namingContext = value;
		}
	}

	internal string containerName
	{
		get
		{
			return base.Value;
		}
		set
		{
			base.Value = value;
		}
	}

	internal string dnsRoot
	{
		get
		{
			return m_dnsRoot;
		}
		set
		{
			m_dnsRoot = value;
		}
	}

	internal string rootServer
	{
		get
		{
			return m_rootServer;
		}
		set
		{
			m_rootServer = value;
		}
	}

	internal string childLDAPFilter
	{
		get
		{
			return m_strChildLDAPFilter;
		}
		set
		{
			m_strChildLDAPFilter = value;
		}
	}

	internal string childBaseQuery
	{
		get
		{
			return m_strChildBaseQuery;
		}
		set
		{
			m_strChildBaseQuery = value;
		}
	}

	internal DomainNodeCheckState DomainChecked
	{
		get
		{
			return m_checkState;
		}
		set
		{
			m_checkState = value;
			base.Checked = m_checkState == DomainNodeCheckState.Checked;
			base.ImageUrl = "/_layouts/images/UNCHECK.GIF";
			switch (m_checkState)
			{
			case DomainNodeCheckState.Checked:
				if (base.ChildNodes.Count == 0)
				{
					base.ImageUrl = "/_layouts/images/CHECK2.GIF";
				}
				else
				{
					base.ImageUrl = "/_layouts/images/CHECKALL.GIF";
				}
				break;
			case DomainNodeCheckState.Partial:
				base.ImageUrl = "/_layouts/images/CHKMRK.GIF";
				break;
			}
		}
	}

	internal bool IsDomain
	{
		get
		{
			return m_fIsDomain;
		}
		set
		{
			m_fIsDomain = value;
		}
	}

	internal string domainName
	{
		get
		{
			return m_domainName;
		}
		set
		{
			m_domainName = value;
		}
	}

	internal Guid objectGuid
	{
		get
		{
			return m_objectGUID;
		}
		set
		{
			m_objectGUID = value;
		}
	}

	internal DomainListTreeNode()
	{
		TrackViewState();
		base.ImageUrl = "/_layouts/images/UNCHECK.GIF";
		base.SelectAction = TreeNodeSelectAction.Select;
		m_fIsExpandable = true;
	}

	internal DomainListTreeNode(string name, string childQuery, string containerName, string namingContext)
		: base(MakeFriendlyName(name), containerName)
	{
		TrackViewState();
		base.ImageUrl = "/_layouts/images/UNCHECK.GIF";
		base.SelectAction = TreeNodeSelectAction.Select;
		m_strChildBaseQuery = childQuery;
		m_namingContext = namingContext;
		m_fIsExpandable = true;
	}

	private static string MakeFriendlyName(string name)
	{
		int num = name.IndexOf('=');
		int num2 = name.IndexOf(',');
		checked
		{
			while (num2 > 0 && num2 < name.Length - 1 && name[num2 - 1] == '\\')
			{
				num2 = name.IndexOf(',', num2 + 1);
			}
			num++;
			if (num > num2 && num2 > 0)
			{
				num = 0;
			}
			if (num2 > 0)
			{
				return name.Substring(num, num2 - num);
			}
			return name.Substring(num);
		}
	}

	protected override object SaveViewState()
	{
		return new object[12]
		{
			base.SaveViewState(),
			DomainChecked,
			namingContext,
			m_fExpanded,
			childLDAPFilter,
			IsExpandable,
			childBaseQuery,
			dnsRoot,
			rootServer,
			IsDomain,
			domainName,
			objectGuid
		};
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = savedState as object[];
			base.LoadViewState(array[0]);
			DomainChecked = (DomainNodeCheckState)array[1];
			namingContext = (string)array[2];
			m_fExpanded = (bool)array[3];
			childLDAPFilter = (string)array[4];
			IsExpandable = (bool)array[5];
			childBaseQuery = (string)array[6];
			dnsRoot = (string)array[7];
			rootServer = (string)array[8];
			IsDomain = (bool)array[9];
			domainName = (string)array[10];
			objectGuid = (Guid)array[11];
		}
	}
}
