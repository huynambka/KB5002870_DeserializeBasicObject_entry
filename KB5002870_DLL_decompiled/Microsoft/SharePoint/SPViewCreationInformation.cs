using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ViewCreationInformation", ServerTypeId = "{a3547807-7266-42f3-b055-afa6e840e458}", ValueObject = true)]
internal class SPViewCreationInformation
{
	private string m_title;

	private StringCollection m_viewFields;

	private string m_query;

	private uint m_rowLimit = 30u;

	private bool m_paged;

	private bool m_setAsDefaultView;

	private SPViewCollection.SPViewType m_viewType;

	private bool m_personalView;

	private int m_baseViewId = -1;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[ClientCallable]
	public StringCollection ViewFields
	{
		get
		{
			return m_viewFields;
		}
		set
		{
			m_viewFields = value;
		}
	}

	[ClientCallableConstraint(FixedId = "SPViewCreationInformationQuery", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid XML fragment that conforms to CamlQueryRoot as specified in [MS-WSSCAML].")]
	[ClientCallable]
	public string Query
	{
		get
		{
			return m_query;
		}
		set
		{
			m_query = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647u)]
	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	[DefaultValue(30)]
	public uint RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			m_rowLimit = value;
		}
	}

	[ClientCallable]
	public bool Paged
	{
		get
		{
			return m_paged;
		}
		set
		{
			m_paged = value;
		}
	}

	[ClientCallable]
	public bool SetAsDefaultView
	{
		get
		{
			return m_setAsDefaultView;
		}
		set
		{
			m_setAsDefaultView = value;
		}
	}

	[ClientCallable(Name = "ViewTypeKind")]
	public SPViewCollection.SPViewType ViewType
	{
		get
		{
			return m_viewType;
		}
		set
		{
			m_viewType = value;
		}
	}

	[ClientCallable]
	public bool PersonalView
	{
		get
		{
			return m_personalView;
		}
		set
		{
			m_personalView = value;
		}
	}

	[ClientCallable]
	public int baseViewId
	{
		get
		{
			return m_baseViewId;
		}
		set
		{
			m_baseViewId = value;
		}
	}
}
