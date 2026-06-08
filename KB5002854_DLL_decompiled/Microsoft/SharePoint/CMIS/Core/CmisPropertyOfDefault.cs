using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyOfDefault : CmisPropertyOfBase
{
	public string SPFieldInternalName => Field.StaticName;

	public string SPFieldTitle => Field.Title;

	private SPField Field
	{
		get
		{
			SPListItem val = base.TargetListItem;
			if (val == null)
			{
				val = base.TargetListItemVersion.ListItem;
			}
			return CoreServiceHelper.GetSPField(val, LocalName);
		}
	}

	public string Id => QueryName;

	public override string LocalName
	{
		get
		{
			if (string.IsNullOrEmpty(localNameField))
			{
				localNameField = CmisPropertyContainerOfVersion.GetLocalNameByQueryName(base.TargetListItem, queryNameField);
			}
			return localNameField;
		}
	}

	public override string QueryName
	{
		get
		{
			if (string.IsNullOrEmpty(queryNameField))
			{
				queryNameField = CmisPropertyContainerOfVersion.GetQueryNameByLocalName(localNameField, null);
			}
			return queryNameField;
		}
	}

	public override string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(displayNameField))
			{
				displayNameField = SPFieldTitle;
			}
			return displayNameField;
		}
	}

	private SPList TargetList
	{
		get
		{
			SPList result = null;
			if (base.TargetListItem != null)
			{
				result = base.TargetListItem.ParentList;
			}
			else if (base.TargetListItemVersion != null)
			{
				result = base.TargetListItemVersion.ListItem.ParentList;
			}
			return result;
		}
	}

	public CmisPropertyOfDefault(string localName, string queryName, SPListItem item)
		: base(item)
	{
		localNameField = localName;
		queryNameField = queryName;
	}

	public override void Update(bool isCreatingObject)
	{
		//IL_0124: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(TargetList, null);
		cmisPropertyContainer.EnsureIsUpdatableByQueryName(QueryName, isCreatingObject);
		object[] value = GetValue();
		if (value != null && value.Length > 1 && !(Field is SPFieldMultiChoice))
		{
			ULS.SendTraceTag(373764u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisValueIsNotSetProperly"));
			ULS.SendTraceTag(373765u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyOdDefault::Update() - Value invalid. Length='{0}'. Throwing.", value.Length.ToString(CultureInfo.InvariantCulture));
			throw new InvalidArgumentException(QueryName, CMISResourcesHelper.GetResourceString("CmisValueIsNotSetProperly"));
		}
		try
		{
			if (value == null || value.Length == 0)
			{
				((SPItem)base.TargetListItem)[LocalName] = null;
			}
			else if (value.Length > 1)
			{
				SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
				object[] array = value;
				foreach (object obj in array)
				{
					if (obj != null)
					{
						val.Add(obj.ToString());
					}
				}
				((SPItem)base.TargetListItem)[LocalName] = ((object)val).ToString();
			}
			else
			{
				((SPItem)base.TargetListItem)[LocalName] = value[0];
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373766u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			throw new InvalidArgumentException(QueryName, ((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
		catch (FormatException ex3)
		{
			ULS.SendTraceTag(406740u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex3.ToString());
			throw new InvalidArgumentException(QueryName, ex3.Message, (Exception)ex3);
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(373767u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex4.ToString());
			throw new InvalidArgumentException(QueryName, ex4.Message, (Exception)ex4);
		}
	}

	public override object[] GetValue()
	{
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (base.OriginalCmisObject == null && base.TargetListItemVersion == null && base.TargetListItem == null && TargetList == null)
		{
			ULS.SendTraceTag(373768u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Both original cmis object and target list item are null. Throwing.");
			throw new InvalidArgumentException(QueryName, CMISResourcesHelper.GetResourceString("BothOriginalCmisObjectAndTargetListItemIsNull"));
		}
		object[] array = null;
		checked
		{
			if (base.OriginalCmisObject != null)
			{
				LocalName = base.OriginalCmisObject.localName;
				DisplayName = base.OriginalCmisObject.displayName;
				PropertyInfo property = ((object)base.OriginalCmisObject).GetType().GetProperty("value");
				object value = property.GetValue(base.OriginalCmisObject, null);
				if (value == null)
				{
					array = null;
				}
				if (value != null)
				{
					array = ((Array)value).Cast<object>().ToArray();
				}
			}
			else if (array == null)
			{
				try
				{
					if (string.IsNullOrEmpty(LocalName))
					{
						ULS.SendTraceTag(373769u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Could not get property='{0}'. Throwing.", (QueryName != null) ? QueryName : "NULL");
						throw new InvalidArgumentException(QueryName, CMISResourcesHelper.GetResourceString("CmisCannotGetProperty"));
					}
					object obj = null;
					obj = ((base.TargetListItemVersion == null) ? ((SPItem)base.TargetListItem)[LocalName] : base.TargetListItemVersion[LocalName]);
					if (obj == null)
					{
						array = new string[1] { "" };
					}
					else
					{
						if (string.IsNullOrEmpty(obj.ToString()))
						{
							obj = "";
						}
						DateTime dateTime = DateTime.MinValue;
						bool flag = false;
						if (obj is DateTime)
						{
							dateTime = (DateTime)obj;
							flag = true;
						}
						DateTime result = dateTime;
						if (flag || DateTime.TryParse(obj.ToString(), out result))
						{
							try
							{
								dateTime = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(result.ToUniversalTime());
								flag = true;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(526391492u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Failed to read DateTime from value '{0}', Caught Exception:'{1}'.", obj.ToString(), ex.ToString());
							}
						}
						if (Field is SPFieldMultiChoice)
						{
							object fieldValue = Field.GetFieldValue(obj.ToString());
							SPFieldMultiChoiceValue val = (SPFieldMultiChoiceValue)((fieldValue is SPFieldMultiChoiceValue) ? fieldValue : null);
							if (val != null)
							{
								array = new string[val.Count];
								for (int i = 0; i < val.Count; i++)
								{
									array[i] = val[i];
								}
							}
						}
						if (array == null)
						{
							array = ((!flag) ? new string[1] { obj.ToString() } : new string[1] { dateTime.ToString(CultureInfo.InvariantCulture) });
						}
					}
					if (IsUserNameField(LocalName) && array.Length > 0)
					{
						string text = array[0] as string;
						if (text.Contains('#'))
						{
							text = text.Substring(text.IndexOf('#') + 1);
							if (string.IsNullOrEmpty(text))
							{
								text = "";
							}
							if (text.Contains('#'))
							{
								text = text.Substring(text.LastIndexOf('#') + 1);
								if (string.IsNullOrEmpty(text))
								{
									text = "";
								}
							}
							array[0] = text;
						}
					}
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(373770u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex2.ToString());
					ULS.SendTraceTag(373771u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisCannotGetProperty"));
					throw new InvalidArgumentException(QueryName, ex2.Message, (Exception)ex2);
				}
			}
			return array;
		}
	}

	private bool IsUserNameField(string fieldName)
	{
		foreach (string userNameField in CmisConstants.UserNameFields)
		{
			if (userNameField.Equals(fieldName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
