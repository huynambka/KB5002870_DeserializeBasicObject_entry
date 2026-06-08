using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Diagnostics;

internal class SqlTraceParameters : MarshalByRefObject
{
	private string connectionString;

	private string traceFileName;

	private string dataSource;

	private int maxFileSize;

	private string userName;

	private string password;

	private List<SqlTraceFilter> filters;

	private List<string> events;

	private string templateFileName;

	private string templateName;

	private bool hideSystemObjects;

	private bool showExecPlan;

	internal string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
		}
	}

	internal string TraceFileName
	{
		get
		{
			return traceFileName;
		}
		set
		{
			traceFileName = value;
			if (traceFileName.EndsWith(".trc"))
			{
				traceFileName = traceFileName.Substring(0, traceFileName.Length - 4);
			}
		}
	}

	internal string DataSource
	{
		get
		{
			return dataSource;
		}
		set
		{
			dataSource = value;
		}
	}

	internal int MaxFileSize
	{
		get
		{
			return maxFileSize;
		}
		set
		{
			maxFileSize = value;
		}
	}

	internal string UserName
	{
		get
		{
			return userName;
		}
		set
		{
			userName = value;
		}
	}

	internal string Password
	{
		get
		{
			return password;
		}
		set
		{
			password = value;
		}
	}

	public List<SqlTraceFilter> Filters
	{
		get
		{
			return filters;
		}
		set
		{
			filters = value;
		}
	}

	public List<string> Events
	{
		get
		{
			return events;
		}
		set
		{
			events = value;
		}
	}

	internal string TemplateFileName
	{
		get
		{
			return templateFileName;
		}
		set
		{
			templateFileName = value;
		}
	}

	internal string TemplateName
	{
		get
		{
			return templateName;
		}
		set
		{
			templateName = value;
		}
	}

	internal bool HideSystemObjects
	{
		get
		{
			return hideSystemObjects;
		}
		set
		{
			hideSystemObjects = value;
		}
	}

	public bool ShowExecutionPlan
	{
		get
		{
			return showExecPlan;
		}
		set
		{
			showExecPlan = value;
		}
	}

	public SqlTraceParameters()
	{
		events = new List<string>();
		filters = new List<SqlTraceFilter>();
		hideSystemObjects = true;
		maxFileSize = 200000000;
	}

	internal void AddFilter(SqlTraceFilter filterEntry)
	{
		if (!filters.Contains(filterEntry))
		{
			filters.Add(filterEntry);
		}
	}

	internal void AddFilters(IEnumerable<SqlTraceFilter> newFilters)
	{
		filters.AddRange(newFilters);
	}

	internal void AddEventAndColumn(string newEvent)
	{
		if (!events.Contains(newEvent))
		{
			events.Add(newEvent);
		}
	}

	internal void AddEvents(string[] newEvents)
	{
		for (int i = 0; i < newEvents.Length; i++)
		{
			if (!events.Contains(newEvents[i]))
			{
				events.Add(newEvents[i]);
			}
		}
	}

	internal void AddEventAndColumn(string eventName, string columnName)
	{
		AddEventAndColumn(eventName + "," + columnName);
	}
}
