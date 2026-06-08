using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal abstract class AbstractSystemUtility : ISystemUtility
{
	public virtual ITypeReflector DefaultTypeReflector => DotNetTypeReflector.Instance;

	public virtual IConnectionManager DefaultConnectionManager => null;

	public AbstractSystemUtility()
	{
	}

	public virtual IEnumerator CreateEntityInstanceDataEnumerator(object rawAdapterEntityInstanceStream, ISharedEntityState sharedEntityState)
	{
		IEnumerable enumerable = rawAdapterEntityInstanceStream as IEnumerable;
		IEnumerator enumerator = ((enumerable == null) ? (rawAdapterEntityInstanceStream as IEnumerator) : null);
		if (enumerable != null)
		{
			return enumerable.GetEnumerator();
		}
		if (enumerator != null)
		{
			return enumerator;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractSystemUtility_cs0"), new object[1] { rawAdapterEntityInstanceStream.GetType().FullName }), "rawAdapterEntityInstanceStream");
	}

	public abstract void ExecuteStatic(IMethodInstance mi, ILobSystemInstance si, object[] args, IExecutionContext context);

	protected virtual string DumpParameters(IMethod method, object[] parameterInstances)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("");
		IMethodInternal methodInternal = method as IMethodInternal;
		foreach (IParameter item in (IEnumerable<IParameter>)methodInternal.GetNonReturnParameters())
		{
			stringBuilder.Append("Parameter '");
			stringBuilder.Append(((IMetadataStruct)item).Name);
			stringBuilder.AppendLine("':");
			try
			{
				stringBuilder.Append(DumpParameter(item, parameterInstances[num]));
			}
			catch
			{
				stringBuilder.Append("... could not print value of Parameter '" + ((IMetadataStruct)item).Name + "'\n");
			}
			num++;
		}
		return stringBuilder.ToString();
	}

	protected virtual string DumpParameter(IParameter p, object instance)
	{
		object value = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)p).GetProperties()).TryGetValue("LogParameterValues", ref value) && Convert.ToBoolean(value, CultureInfo.InvariantCulture))
		{
			StringBuilder stringBuilder = new StringBuilder();
			ITypeDescriptor rootTypeDescriptor = p.GetRootTypeDescriptor();
			ITypeReflector typeReflector = p.TypeReflector;
			DumpNode(rootTypeDescriptor, rootTypeDescriptor, instance, typeReflector, stringBuilder, "");
			return stringBuilder.ToString();
		}
		if (instance == null)
		{
			return "<null>";
		}
		return string.Format(CultureInfo.InvariantCulture, "An instance of type '{0}'.", new object[1] { instance.GetType().AssemblyQualifiedName });
	}

	private void DumpNode(ITypeDescriptor td, ITypeDescriptor instanceRoot, object instance, ITypeReflector tr, StringBuilder output, string padding)
	{
		if (td.IsLeaf())
		{
			output.Append(padding);
			output.Append("TypeDesc ");
			output.Append(((IMetadataStruct)td).Name);
			output.Append(": ");
			object obj = null;
			IFilterDescriptor val = null;
			if (td.IsFilterDescriptorSet)
			{
				val = td.GetFilterDescriptor();
			}
			obj = ((val == null || !val.FilterType.Equals(typeof(PasswordCredentialFilter))) ? tr.Get(td, instanceRoot, instance) : "****");
			if (obj != null)
			{
				output.AppendLine(obj.ToString());
			}
			else
			{
				output.AppendLine("null");
			}
			return;
		}
		output.Append(padding);
		output.Append("TypeDesc ");
		output.Append(((IMetadataStruct)td).Name);
		output.AppendLine(": ");
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)td.GetChildTypeDescriptors())
		{
			DumpNode(item, td, tr.Get(td, instanceRoot, instance), tr, output, padding + "   ");
		}
	}

	protected virtual string DumpSignature(IMethod m)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IMethodInternal methodInternal = m as IMethodInternal;
		foreach (IParameter item in (IEnumerable<IParameter>)methodInternal.GetNonReturnParameters())
		{
			stringBuilder.Append(item.GetRootTypeDescriptor().TypeName);
			stringBuilder.Append(" ");
			stringBuilder.Append(((IMetadataStruct)item).Name);
			stringBuilder.Append(", ");
		}
		return stringBuilder.ToString();
	}

	internal abstract string GetLobServerName(ILobSystemInstance li);
}
