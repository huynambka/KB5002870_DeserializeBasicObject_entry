using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019E3 RID: 6627
	internal class SqlTraceParameters : MarshalByRefObject
	{
		// Token: 0x06010B46 RID: 68422 RVA: 0x0067677D File Offset: 0x0067497D
		public SqlTraceParameters()
		{
			this.events = new List<string>();
			this.filters = new List<SqlTraceFilter>();
			this.hideSystemObjects = true;
			this.maxFileSize = 200000000;
		}

		// Token: 0x170052D4 RID: 21204
		// (get) Token: 0x06010B47 RID: 68423 RVA: 0x006767AD File Offset: 0x006749AD
		// (set) Token: 0x06010B48 RID: 68424 RVA: 0x006767B5 File Offset: 0x006749B5
		internal string ConnectionString
		{
			get
			{
				return this.connectionString;
			}
			set
			{
				this.connectionString = value;
			}
		}

		// Token: 0x170052D5 RID: 21205
		// (get) Token: 0x06010B49 RID: 68425 RVA: 0x006767BE File Offset: 0x006749BE
		// (set) Token: 0x06010B4A RID: 68426 RVA: 0x006767C6 File Offset: 0x006749C6
		internal string TraceFileName
		{
			get
			{
				return this.traceFileName;
			}
			set
			{
				this.traceFileName = value;
				if (this.traceFileName.EndsWith(".trc"))
				{
					this.traceFileName = this.traceFileName.Substring(0, this.traceFileName.Length - 4);
				}
			}
		}

		// Token: 0x170052D6 RID: 21206
		// (get) Token: 0x06010B4B RID: 68427 RVA: 0x00676800 File Offset: 0x00674A00
		// (set) Token: 0x06010B4C RID: 68428 RVA: 0x00676808 File Offset: 0x00674A08
		internal string DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				this.dataSource = value;
			}
		}

		// Token: 0x170052D7 RID: 21207
		// (get) Token: 0x06010B4D RID: 68429 RVA: 0x00676811 File Offset: 0x00674A11
		// (set) Token: 0x06010B4E RID: 68430 RVA: 0x00676819 File Offset: 0x00674A19
		internal int MaxFileSize
		{
			get
			{
				return this.maxFileSize;
			}
			set
			{
				this.maxFileSize = value;
			}
		}

		// Token: 0x170052D8 RID: 21208
		// (get) Token: 0x06010B4F RID: 68431 RVA: 0x00676822 File Offset: 0x00674A22
		// (set) Token: 0x06010B50 RID: 68432 RVA: 0x0067682A File Offset: 0x00674A2A
		internal string UserName
		{
			get
			{
				return this.userName;
			}
			set
			{
				this.userName = value;
			}
		}

		// Token: 0x170052D9 RID: 21209
		// (get) Token: 0x06010B51 RID: 68433 RVA: 0x00676833 File Offset: 0x00674A33
		// (set) Token: 0x06010B52 RID: 68434 RVA: 0x0067683B File Offset: 0x00674A3B
		internal string Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.password = value;
			}
		}

		// Token: 0x170052DA RID: 21210
		// (get) Token: 0x06010B53 RID: 68435 RVA: 0x00676844 File Offset: 0x00674A44
		// (set) Token: 0x06010B54 RID: 68436 RVA: 0x0067684C File Offset: 0x00674A4C
		public List<SqlTraceFilter> Filters
		{
			get
			{
				return this.filters;
			}
			set
			{
				this.filters = value;
			}
		}

		// Token: 0x06010B55 RID: 68437 RVA: 0x00676855 File Offset: 0x00674A55
		internal void AddFilter(SqlTraceFilter filterEntry)
		{
			if (!this.filters.Contains(filterEntry))
			{
				this.filters.Add(filterEntry);
			}
		}

		// Token: 0x06010B56 RID: 68438 RVA: 0x00676871 File Offset: 0x00674A71
		internal void AddFilters(IEnumerable<SqlTraceFilter> newFilters)
		{
			this.filters.AddRange(newFilters);
		}

		// Token: 0x170052DB RID: 21211
		// (get) Token: 0x06010B57 RID: 68439 RVA: 0x0067687F File Offset: 0x00674A7F
		// (set) Token: 0x06010B58 RID: 68440 RVA: 0x00676887 File Offset: 0x00674A87
		public List<string> Events
		{
			get
			{
				return this.events;
			}
			set
			{
				this.events = value;
			}
		}

		// Token: 0x06010B59 RID: 68441 RVA: 0x00676890 File Offset: 0x00674A90
		internal void AddEventAndColumn(string newEvent)
		{
			if (!this.events.Contains(newEvent))
			{
				this.events.Add(newEvent);
			}
		}

		// Token: 0x06010B5A RID: 68442 RVA: 0x006768AC File Offset: 0x00674AAC
		internal void AddEvents(string[] newEvents)
		{
			for (int i = 0; i < newEvents.Length; i++)
			{
				if (!this.events.Contains(newEvents[i]))
				{
					this.events.Add(newEvents[i]);
				}
			}
		}

		// Token: 0x06010B5B RID: 68443 RVA: 0x006768E5 File Offset: 0x00674AE5
		internal void AddEventAndColumn(string eventName, string columnName)
		{
			this.AddEventAndColumn(eventName + "," + columnName);
		}

		// Token: 0x170052DC RID: 21212
		// (get) Token: 0x06010B5C RID: 68444 RVA: 0x006768F9 File Offset: 0x00674AF9
		// (set) Token: 0x06010B5D RID: 68445 RVA: 0x00676901 File Offset: 0x00674B01
		internal string TemplateFileName
		{
			get
			{
				return this.templateFileName;
			}
			set
			{
				this.templateFileName = value;
			}
		}

		// Token: 0x170052DD RID: 21213
		// (get) Token: 0x06010B5E RID: 68446 RVA: 0x0067690A File Offset: 0x00674B0A
		// (set) Token: 0x06010B5F RID: 68447 RVA: 0x00676912 File Offset: 0x00674B12
		internal string TemplateName
		{
			get
			{
				return this.templateName;
			}
			set
			{
				this.templateName = value;
			}
		}

		// Token: 0x170052DE RID: 21214
		// (get) Token: 0x06010B60 RID: 68448 RVA: 0x0067691B File Offset: 0x00674B1B
		// (set) Token: 0x06010B61 RID: 68449 RVA: 0x00676923 File Offset: 0x00674B23
		internal bool HideSystemObjects
		{
			get
			{
				return this.hideSystemObjects;
			}
			set
			{
				this.hideSystemObjects = value;
			}
		}

		// Token: 0x170052DF RID: 21215
		// (get) Token: 0x06010B62 RID: 68450 RVA: 0x0067692C File Offset: 0x00674B2C
		// (set) Token: 0x06010B63 RID: 68451 RVA: 0x00676934 File Offset: 0x00674B34
		public bool ShowExecutionPlan
		{
			get
			{
				return this.showExecPlan;
			}
			set
			{
				this.showExecPlan = value;
			}
		}

		// Token: 0x0400AB70 RID: 43888
		private string connectionString;

		// Token: 0x0400AB71 RID: 43889
		private string traceFileName;

		// Token: 0x0400AB72 RID: 43890
		private string dataSource;

		// Token: 0x0400AB73 RID: 43891
		private int maxFileSize;

		// Token: 0x0400AB74 RID: 43892
		private string userName;

		// Token: 0x0400AB75 RID: 43893
		private string password;

		// Token: 0x0400AB76 RID: 43894
		private List<SqlTraceFilter> filters;

		// Token: 0x0400AB77 RID: 43895
		private List<string> events;

		// Token: 0x0400AB78 RID: 43896
		private string templateFileName;

		// Token: 0x0400AB79 RID: 43897
		private string templateName;

		// Token: 0x0400AB7A RID: 43898
		private bool hideSystemObjects;

		// Token: 0x0400AB7B RID: 43899
		private bool showExecPlan;
	}
}
