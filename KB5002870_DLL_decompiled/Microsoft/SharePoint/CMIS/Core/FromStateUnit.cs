using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

internal class FromStateUnit : StateUnit
{
	private string tableAliasField;

	private string camlField;

	public string TableAlias
	{
		get
		{
			return tableAliasField;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(373322u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromStateUnit::TableAlias::Set - value is null or empty. Throwing.");
				throw CreateException();
			}
			tableAliasField = value;
		}
	}

	public override string Key
	{
		get
		{
			return base.Key;
		}
		set
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Expected O, but got Unknown
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(373323u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromStateUnit::Key - Value '{0}' is invalid. Throwing.", (value != null) ? value : "NULL");
				throw CreateException();
			}
			value = value.Trim();
			string text = base.ParentClause.DeNormalize(value).Trim();
			if (StringHelper.TrimString(text) == text)
			{
				string content = base.ParentClause.NormalizeQuota(value);
				text = StringHelper.ReplaceFirstString(content, " as ", " ", 0, StringComparison.OrdinalIgnoreCase);
				text = StringHelper.RemoveRedudantSpace(text);
				string[] array = text.Split(' ');
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					array[i] = StringHelper.TrimString(base.ParentClause.DeNormalize(array[i]));
				}
				if (array.Length > 2)
				{
					ULS.SendTraceTag(373324u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromStateUnit::Key - contentTypeName '{0}' is invalid. It has more than 2 ' '  parts. Throwing.", (text != null) ? text : "NULL");
					throw CreateException();
				}
				if (array.Length == 2)
				{
					text = array[0];
					TableAlias = array[1];
				}
			}
			else
			{
				text = StringHelper.TrimString(text);
			}
			string text2 = null;
			if (string.Equals(text, "cmis:document", StringComparison.OrdinalIgnoreCase))
			{
				SPContentType sPDocumentContentType = CoreServiceHelper.GetSPDocumentContentType(base.ParentClause.parentSQLParser.targetList);
				if (sPDocumentContentType != null)
				{
					text2 = ((object)sPDocumentContentType.Parent.Id/*cast due to .constrained prefix*/).ToString();
				}
			}
			else if (string.Equals(text, "cmis:folder", StringComparison.OrdinalIgnoreCase))
			{
				SPContentType sPFolderContentType = CoreServiceHelper.GetSPFolderContentType(base.ParentClause.parentSQLParser.targetList);
				if (sPFolderContentType != null)
				{
					text2 = ((object)sPFolderContentType.Parent.Id/*cast due to .constrained prefix*/).ToString();
				}
			}
			else if (string.Equals(text, "cmis:relationship", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "cmis:policy", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(373325u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromStateUnit::Key - contentTypeName '{0}' is invalid. Throwing.", (text != null) ? text : "NULL");
				throw new InvalidArgumentException("statement", text);
			}
			if (string.IsNullOrEmpty(text2))
			{
				foreach (SPContentType item in (SPBaseCollection)base.ParentClause.parentSQLParser.targetList.ContentTypes)
				{
					SPContentType val = item;
					if (string.Equals(StringHelper.MakeBNFCompliant(val.Name), text, StringComparison.OrdinalIgnoreCase))
					{
						text2 = ((object)val.Parent.Id/*cast due to .constrained prefix*/).ToString();
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(373326u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromStateUnit::Key - contentTypeId '{0}' is invalid. Throwing.", (text2 != null) ? text2 : "NULL");
				throw new HasNoContentType(text);
			}
			base.Key = text2;
		}
	}

	internal string Caml
	{
		get
		{
			if (!string.IsNullOrEmpty(camlField))
			{
				return camlField;
			}
			string format = "<BeginsWith><FieldRef Name='ContentTypeId' /><Value Type='ContentTypeId'>{0}</Value></BeginsWith>";
			camlField = string.Format(CultureInfo.CurrentCulture, format, new object[1] { Key });
			if (nextSibbling != null)
			{
				camlField = "<or>" + camlField + ((FromStateUnit)nextSibbling).Caml + "</or>";
			}
			return camlField;
		}
	}

	public FromStateUnit(ClauseBase parent)
		: base(parent)
	{
		base.source = StateSource.ClauseFrom;
		logicWithNext = StateUnitLogic.NotSet;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.ToString());
		string text = Caml;
		if (text != null)
		{
			text = text.Replace(Environment.NewLine, string.Empty);
			text = StringHelper.RemoveRedudantSpace(text);
		}
		stringBuilder.AppendLine("Caml: " + text);
		return stringBuilder.ToString();
	}
}
