using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermStoreGenericObjectConverter : JavaScriptConverter
{
	public override IEnumerable<Type> SupportedTypes => new ReadOnlyCollection<Type>(new List<Type>(new Type[4]
	{
		typeof(TermStoreGenericObject),
		typeof(TermStoreGenericParent),
		typeof(TermLanguageSpecificInfo),
		typeof(TSMTReturnObject)
	}));

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		TermStoreGenericObject termStoreGenericObject = obj as TermStoreGenericObject;
		TermStoreGenericParent termStoreGenericParent = obj as TermStoreGenericParent;
		TermLanguageSpecificInfo termLanguageSpecificInfo = obj as TermLanguageSpecificInfo;
		TSMTReturnObject tSMTReturnObject = obj as TSMTReturnObject;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (termStoreGenericObject != null)
		{
			dictionary.Add("Tp", termStoreGenericObject.Tp);
			if (!string.IsNullOrEmpty(termStoreGenericObject.Cb))
			{
				dictionary.Add("Cb", termStoreGenericObject.Cb);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Ds))
			{
				dictionary.Add("Ds", termStoreGenericObject.Ds);
			}
			dictionary.Add("Dw", termStoreGenericObject.Dw);
			if (!string.IsNullOrEmpty(termStoreGenericObject.Gm))
			{
				dictionary.Add("Gm", termStoreGenericObject.Gm);
			}
			if (termStoreGenericObject.Cc > 0)
			{
				dictionary.Add("Cc", termStoreGenericObject.Cc);
			}
			dictionary.Add("Id", termStoreGenericObject.Id);
			if (termStoreGenericObject.Ha)
			{
				dictionary.Add("Ha", true);
			}
			if (termStoreGenericObject.Hb)
			{
				dictionary.Add("Hb", true);
			}
			if (termStoreGenericObject.Ig)
			{
				dictionary.Add("Ig", termStoreGenericObject.Ig);
			}
			if (termStoreGenericObject.Iscg)
			{
				dictionary.Add("Iscg", termStoreGenericObject.Iscg);
			}
			if (termStoreGenericObject.Iro)
			{
				dictionary.Add("Iro", termStoreGenericObject.Iro);
			}
			if (termStoreGenericObject.Ik)
			{
				dictionary.Add("Ik", termStoreGenericObject.Ik);
			}
			if (termStoreGenericObject.Io)
			{
				dictionary.Add("Io", termStoreGenericObject.Io);
			}
			if (termStoreGenericObject.Ip)
			{
				dictionary.Add("Ip", termStoreGenericObject.Ip);
			}
			if (termStoreGenericObject.Ir)
			{
				dictionary.Add("Ir", termStoreGenericObject.Ir);
			}
			if (termStoreGenericObject.Irp)
			{
				dictionary.Add("Irp", termStoreGenericObject.Irp);
			}
			if (termStoreGenericObject.Sw)
			{
				dictionary.Add("Sw", termStoreGenericObject.Sw);
			}
			if (termStoreGenericObject.So)
			{
				dictionary.Add("So", termStoreGenericObject.So);
			}
			if (termStoreGenericObject.Is)
			{
				dictionary.Add("Is", termStoreGenericObject.Is);
			}
			if (termStoreGenericObject.It)
			{
				dictionary.Add("It", termStoreGenericObject.It);
			}
			if (termStoreGenericObject.Rl)
			{
				dictionary.Add("Rl", termStoreGenericObject.Rl);
			}
			if (termStoreGenericObject.Lb != null && termStoreGenericObject.Lb.Count > 0)
			{
				dictionary.Add("Lb", termStoreGenericObject.Lb);
			}
			dictionary.Add("Nm", termStoreGenericObject.Nm);
			if (!string.IsNullOrEmpty(termStoreGenericObject.Ow))
			{
				dictionary.Add("Ow", termStoreGenericObject.Ow);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Sh))
			{
				dictionary.Add("Sh", termStoreGenericObject.Sh);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Sp))
			{
				dictionary.Add("Sp", termStoreGenericObject.Sp);
			}
			if (termStoreGenericObject.Tb)
			{
				dictionary.Add("Tb", termStoreGenericObject.Tb);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.La))
			{
				dictionary.Add("La", termStoreGenericObject.La);
			}
			dictionary.Add("Lm", termStoreGenericObject.Lm);
			if (!string.IsNullOrEmpty(termStoreGenericObject.Dl))
			{
				dictionary.Add("Dl", termStoreGenericObject.Dl);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Di))
			{
				dictionary.Add("Di", termStoreGenericObject.Di);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.OLa))
			{
				dictionary.Add("OLa", termStoreGenericObject.OLa);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.OWL))
			{
				dictionary.Add("OWL", termStoreGenericObject.OWL);
			}
			if (termStoreGenericObject.Ic)
			{
				dictionary.Add("Ic", termStoreGenericObject.Ic);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Mt))
			{
				dictionary.Add("Mt", termStoreGenericObject.Mt);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.SCP))
			{
				dictionary.Add("SCP", termStoreGenericObject.SCP);
			}
			if (!string.IsNullOrEmpty(termStoreGenericObject.Scu))
			{
				dictionary.Add("Scu", termStoreGenericObject.Scu);
			}
		}
		else if (termStoreGenericParent != null)
		{
			dictionary.Add("Ch", termStoreGenericParent.Ch);
			dictionary.Add("PId", termStoreGenericParent.PId);
			dictionary.Add("Pn", termStoreGenericParent.PN);
		}
		else if (termLanguageSpecificInfo != null)
		{
			dictionary.Add("Lc", termLanguageSpecificInfo.Lc);
			dictionary.Add("Ds", termLanguageSpecificInfo.Ds);
			dictionary.Add("Ln", termLanguageSpecificInfo.Ln);
		}
		else if (tSMTReturnObject != null)
		{
			dictionary.Add("Lm", DateTime.Now.ToUniversalTime().Ticks);
			dictionary.Add("Error", tSMTReturnObject.Error);
			dictionary.Add("Content", tSMTReturnObject.Content);
			dictionary.Add("OtherData", tSMTReturnObject.OtherData);
			if (tSMTReturnObject.PinData != null)
			{
				dictionary.Add("PinData", tSMTReturnObject.PinData);
			}
			if (tSMTReturnObject.NewKeywordId != null)
			{
				dictionary.Add("NewKeywordId", tSMTReturnObject.NewKeywordId);
			}
		}
		return dictionary;
	}

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		return null;
	}
}
