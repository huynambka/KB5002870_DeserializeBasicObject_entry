using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Security;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal abstract class TransformerUIBase : CompositeControl, ITransformerConfigurationControl, IPostBackEventHandler
{
	private string _resourcePath;

	private static readonly object EventCancelled = new object();

	private static readonly object EventFinished = new object();

	private static readonly object EventFinishClicked = new object();

	private static readonly object EventConfigurationLoaded = new object();

	private TransformerConfigurationRecord _currentConfiguration;

	private readonly Button _finishButton = new Button();

	protected TransformerConfigurationRecord CurrentConfiguration
	{
		get
		{
			return _currentConfiguration;
		}
		set
		{
			_currentConfiguration = value;
		}
	}

	protected bool IsFinishEnabled
	{
		set
		{
			_finishButton.Enabled = value;
		}
	}

	protected bool IsProviderConsumerTransformationsEmpty => CurrentConfiguration.ProviderConsumerTransformations.Records.Count == 0;

	protected bool IsProviderConsumerTransformationsIncomplete
	{
		get
		{
			foreach (TransformProviderConsumerRecord record in CurrentConfiguration.ProviderConsumerTransformations.Records)
			{
				if (string.IsNullOrEmpty(record.ConsumerParameterName) || string.IsNullOrEmpty(record.DisplayColumnName) || string.IsNullOrEmpty(record.ProviderParameterName))
				{
					return true;
				}
			}
			return false;
		}
	}

	protected string ResourcePath => _resourcePath;

	protected virtual bool IsValidState
	{
		get
		{
			if (IsProviderConsumerTransformationsEmpty || IsProviderConsumerTransformationsIncomplete)
			{
				return false;
			}
			return true;
		}
	}

	public event EventHandler FinishClicked
	{
		add
		{
			base.Events.AddHandler(EventFinishClicked, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventFinishClicked, value);
		}
	}

	public event EventHandler Cancelled
	{
		add
		{
			base.Events.AddHandler(EventCancelled, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventCancelled, value);
		}
	}

	public event EventHandler Succeeded
	{
		add
		{
			base.Events.AddHandler(EventFinished, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventFinished, value);
		}
	}

	public event EventHandler ConfigurationLoaded
	{
		add
		{
			base.Events.AddHandler(EventConfigurationLoaded, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventConfigurationLoaded, value);
		}
	}

	public virtual TableRow CreateHeaderRow()
	{
		TableRow tableRow = new TableRow();
		if (Page.IsPostBack)
		{
			TableCell tableCell = new TableCell();
			tableCell.BackColor = Color.White;
			TransformerHeader transformerHeader = new TransformerHeader();
			transformerHeader.Title = InternalHelper.GetString("TransformerHeaderTitle");
			transformerHeader.Description = InternalHelper.GetString("TransformerHeaderDescription");
			transformerHeader.DisplayImagePath = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}ppstransformertitle.png", new object[1] { _resourcePath }));
			tableCell.Controls.Add(transformerHeader);
			tableRow.Cells.Add(tableCell);
		}
		return tableRow;
	}

	public abstract TableRow CreateContentRow();

	public virtual TableRow CreateGutterRow()
	{
		if (!Page.IsPostBack)
		{
			return new TableRow();
		}
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		_finishButton.ID = "finishButton";
		_finishButton.Text = InternalHelper.GetString("TransformerApplyButtonText");
		_finishButton.Click += OnFinishButtonClick;
		Button button = new Button();
		button.ID = "cancelButton";
		button.Text = InternalHelper.GetString("TransformerCancelButtonText");
		button.Click += OnCancelButtonClick;
		tableRow.HorizontalAlign = HorizontalAlign.Right;
		tableCell.Controls.Add(_finishButton);
		tableCell.Controls.Add(new LiteralControl("<span>&nbsp;&nbsp;</span>"));
		tableCell.Controls.Add(button);
		tableRow.Cells.Add(tableCell);
		return tableRow;
	}

	protected virtual void OnNotValidState()
	{
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (current != null)
		{
			string script = (IsProviderConsumerTransformationsEmpty ? string.Format(CultureInfo.InvariantCulture, "alert('{0}')", new object[1] { InternalHelper.GetString("TransformerNoConnectionsDefined") }) : ((!IsProviderConsumerTransformationsIncomplete) ? string.Format(CultureInfo.InvariantCulture, "alert('{0}')", new object[1] { InternalHelper.GetString("TransformerUnknownError") }) : string.Format(CultureInfo.InvariantCulture, "alert('{0}')", new object[1] { InternalHelper.GetString("TransformerIncompleteConnections") })));
			string key = "stateNotValid";
			ScriptManager.RegisterStartupScript(Page, Page.GetType(), key, script, addScriptTags: true);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (ScriptManager.GetCurrent(Page) == null)
		{
			Controls.AddAt(0, new ScriptManager());
		}
		ScriptManager current = ScriptManager.GetCurrent(Page);
		current.ScriptMode = ScriptMode.Release;
		current.AsyncPostBackError += scriptManager_AsyncPostBackError;
	}

	protected override void OnLoad(EventArgs e)
	{
		_resourcePath = ServerUrl.ResourcesUri.OriginalString;
		base.OnLoad(e);
		Table table = new Table();
		table.Rows.Add(CreateHeaderRow());
		table.Rows.Add(CreateContentRow());
		table.Rows.Add(CreateGutterRow());
		Controls.Add(table);
		if (ScriptManager.GetCurrent(Page) == null)
		{
			Page.Controls.Add(new ScriptManager());
		}
		if (!Page.IsPostBack)
		{
			string script = string.Format(CultureInfo.InvariantCulture, "\r\nvar xFormInfo = '';\r\nif (window.showModalDialog)   \r\n{{\r\n    if (null == window.dialogArguments) // FF 3.x\r\n    {{\r\n        xFormInfo = window.name;\r\n    }}\r\n    else    // IE\r\n    {{\r\n        xFormInfo = window.dialogArguments.xFormInfo;\r\n    }}\r\n}}\r\nelse if (window.open)   // FF 2.x, et al.\r\n{{\r\n    xFormInfo = window.name;\r\n}}\r\nsetTimeout('__doPostBack(\\'{0}\\', xFormInfo);', 500);\r\n", new object[1] { UniqueID });
			string key = "ajaxSetConfiguration";
			ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), key, script, addScriptTags: true);
		}
	}

	private void OnCancelButtonClick(object sender, EventArgs e)
	{
		((EventHandler)base.Events[EventCancelled])?.Invoke(this, e);
	}

	private void OnFinishButtonClick(object sender, EventArgs e)
	{
		((EventHandler)base.Events[EventFinishClicked])?.Invoke(this, e);
		if (IsValidState)
		{
			((EventHandler)base.Events[EventFinished])?.Invoke(this, e);
		}
		else
		{
			OnNotValidState();
		}
	}

	private static void scriptManager_AsyncPostBackError(object sender, AsyncPostBackErrorEventArgs e)
	{
	}

	protected static TransformerConfigurationRecord DeserializeStringToObject(string aString)
	{
		TransformerConfigurationRecord result = null;
		if (!string.IsNullOrEmpty(aString))
		{
			byte[] bytes = Convert.FromBase64String(aString);
			object obj = DeserializeByteArrayToObject(bytes);
			result = (TransformerConfigurationRecord)((obj is TransformerConfigurationRecord) ? obj : null);
		}
		return result;
	}

	private static object DeserializeByteArrayToObject(byte[] bytes)
	{
		PPSObjectStateFormatter pPSObjectStateFormatter = new PPSObjectStateFormatter();
		if (bytes == null || bytes.Length == 0)
		{
			return null;
		}
		MemoryStream inputStream = new MemoryStream(bytes);
		Type[] allowList = new Type[8]
		{
			typeof(TransformerConfigurationRecord),
			typeof(ProviderConsumerTransformations),
			typeof(TransformProviderConsumerRecord),
			typeof(List<TransformProviderConsumerRecord>),
			typeof(TransformConditionalVisibilityRecord),
			typeof(bool),
			typeof(List<string>),
			typeof(string)
		};
		pPSObjectStateFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(allowList), allowAllEnums: false, null);
		try
		{
			return pPSObjectStateFormatter.Deserialize(inputStream);
		}
		catch (SafeSerialization.BlockedTypeException)
		{
			throw WebPartException.InvalidTransformerConfigurationRecord();
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (string.IsNullOrEmpty(eventArgument))
		{
			CurrentConfiguration = new TransformerConfigurationRecord();
		}
		else
		{
			try
			{
				CurrentConfiguration = DeserializeStringToObject(SPHttpUtility.UrlKeyValueDecode(eventArgument));
			}
			catch
			{
				CurrentConfiguration = new TransformerConfigurationRecord();
			}
		}
		((EventHandler)base.Events[EventConfigurationLoaded])?.Invoke(this, null);
	}
}
