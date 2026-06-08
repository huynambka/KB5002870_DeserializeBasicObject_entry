using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Data;

[ParseChildren(ChildrenAsProperties = true)]
[PersistChildren(false)]
public sealed class AccessServicesDataSource : DataSourceControl
{
	private const string DefaultViewName = "DefaultView";

	private AccessServicesDataSourceView m_dataSourceView;

	private SPWeb m_web;

	public string SelectCommand
	{
		get
		{
			return View.SelectCommand;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			View.SelectCommand = value;
		}
	}

	public string SessionId
	{
		get
		{
			return View.SessionId;
		}
		set
		{
			View.SessionId = value;
		}
	}

	public string Restriction
	{
		get
		{
			return View.Restriction;
		}
		set
		{
			View.Restriction = value;
		}
	}

	public string Filter
	{
		get
		{
			return View.Filter;
		}
		set
		{
			View.Filter = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => View.SelectParameters;

	public Collection<AggregateExpression> AggregateExpressions => View.AggregateExpressions;

	internal SPWeb Web => m_web;

	private AccessServicesDataSourceView View
	{
		get
		{
			if (m_dataSourceView == null)
			{
				m_dataSourceView = new AccessServicesDataSourceView(this, "DefaultView", m_web);
			}
			return m_dataSourceView;
		}
	}

	public AccessServicesDataSource()
	{
		GetSPWeb();
	}

	internal AccessServicesDataSource(SPWeb web)
	{
		m_web = web;
	}

	public void CloseSession()
	{
		if (m_dataSourceView != null)
		{
			m_dataSourceView.CloseSession();
		}
	}

	internal object GetAggregateValue(AggregateExpression expression)
	{
		if (View.AggregateValues != null && View.AggregateValues.Count > 0)
		{
			int num = AggregateExpressions.IndexOf(expression);
			if (num != -1)
			{
				return View.AggregateValues[num];
			}
		}
		return null;
	}

	internal SchemaFields GetSchemaFields()
	{
		return View.SchemaFields;
	}

	internal int GetTotalRowCount()
	{
		return View.TotalRowCount;
	}

	internal int GetFirstRow()
	{
		return View.FirstRow;
	}

	protected override DataSourceView GetView(string viewName)
	{
		return View;
	}

	protected override ICollection GetViewNames()
	{
		return new string[1] { "DefaultView" };
	}

	private void GetSPWeb()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			m_web = SPControl.GetContextWeb(current);
		}
		if (m_web == null)
		{
			ULS.SendTraceTag(5275669u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "AccessServicesDataSource.Web.get: Unable to get SharePoint context.");
			string message = StringManager.GetString(StringManager.StringId.DataSourceControl_SPContextRequired, StringManager.EncodingType.NoEncoding, BrandStrings.AccessDataSourceControl, BrandStrings.OfficeServerFull);
			throw new InvalidOperationException(message);
		}
	}
}
