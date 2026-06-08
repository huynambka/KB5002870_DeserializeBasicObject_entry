using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal abstract class AbstractSystemUtility : IDataSystemUtility, ISystemUtility
{
	public AbstractSystemUtility()
	{
	}

	public virtual IEntityInstanceEnumerator CreateEntityInstanceDataReader(object rawAdapterEntityInstanceStream, SharedEntityState sharedEntityState)
	{
		if (rawAdapterEntityInstanceStream is IEnumerable)
		{
			return new EntityInstanceEnumeratorBase(((IEnumerable)rawAdapterEntityInstanceStream).GetEnumerator(), sharedEntityState);
		}
		if (rawAdapterEntityInstanceStream is IEnumerator)
		{
			return new EntityInstanceEnumeratorBase((IEnumerator)rawAdapterEntityInstanceStream, sharedEntityState);
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8876), new object[1] { rawAdapterEntityInstanceStream.GetType().FullName }), "rawAdapterEntityInstanceStream");
	}

	public abstract void ExecuteStatic(MethodInstance mi, LobSystemInstance si, ref object[] args);

	protected virtual string DumpParameters(Method method, object[] parameterInstances)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("");
		foreach (Parameter inputParameter in method.GetInputParameters())
		{
			stringBuilder.Append("Parameter '");
			stringBuilder.Append(inputParameter.Name);
			stringBuilder.AppendLine("':");
			try
			{
				stringBuilder.Append(DumpParameter(inputParameter, parameterInstances[num]));
			}
			catch
			{
				stringBuilder.Append("... could not print value of Parameter '" + inputParameter.Name + "'\n");
			}
			num = checked(num + 1);
		}
		return stringBuilder.ToString();
	}

	protected virtual string DumpParameter(Parameter p, object instance)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TypeDescriptor rootTypeDescriptor = p.GetRootTypeDescriptor();
		ITypeReflector typeReflector = p.TypeReflector;
		DumpNode(rootTypeDescriptor, rootTypeDescriptor, instance, typeReflector, stringBuilder, "");
		return stringBuilder.ToString();
	}

	private void DumpNode(TypeDescriptor td, TypeDescriptor instanceRoot, object instance, ITypeReflector tr, StringBuilder output, string padding)
	{
		if (td.IsLeaf())
		{
			output.Append(padding);
			output.Append("TypeDesc ");
			output.Append(td.Name);
			output.Append(": ");
			object obj = null;
			FilterDescriptor filterDescriptor = null;
			if (td.IsFilterDescriptorSet)
			{
				filterDescriptor = td.GetFilterDescriptor();
			}
			obj = ((filterDescriptor == null || !filterDescriptor.FilterType.Equals(typeof(PasswordCredentialFilter))) ? tr.Get(td, instanceRoot, instance) : "****");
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
		output.Append(td.Name);
		output.AppendLine(": ");
		foreach (TypeDescriptor childTypeDescriptor in td.GetChildTypeDescriptors())
		{
			DumpNode(childTypeDescriptor, td, tr.Get(td, instanceRoot, instance), tr, output, padding + "   ");
		}
	}

	protected virtual string DumpSignature(Method m)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Parameter inputParameter in m.GetInputParameters())
		{
			stringBuilder.Append(inputParameter.GetRootTypeDescriptor().TypeName);
			stringBuilder.Append(" ");
			stringBuilder.Append(inputParameter.Name);
			stringBuilder.Append(", ");
		}
		return stringBuilder.ToString();
	}
}
