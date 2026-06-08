using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E6 RID: 14054
	internal abstract class AbstractSystemUtility : ISystemUtility
	{
		// Token: 0x06020820 RID: 133152 RVA: 0x00B42671 File Offset: 0x00B40871
		public AbstractSystemUtility()
		{
		}

		// Token: 0x1700A5E1 RID: 42465
		// (get) Token: 0x06020821 RID: 133153 RVA: 0x00B42679 File Offset: 0x00B40879
		public virtual ITypeReflector DefaultTypeReflector
		{
			get
			{
				return DotNetTypeReflector.Instance;
			}
		}

		// Token: 0x1700A5E2 RID: 42466
		// (get) Token: 0x06020822 RID: 133154 RVA: 0x00B42680 File Offset: 0x00B40880
		public virtual IConnectionManager DefaultConnectionManager
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06020823 RID: 133155 RVA: 0x00B42684 File Offset: 0x00B40884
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
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractSystemUtility_cs0"), new object[] { rawAdapterEntityInstanceStream.GetType().FullName }), "rawAdapterEntityInstanceStream");
		}

		// Token: 0x06020824 RID: 133156
		public abstract void ExecuteStatic(IMethodInstance mi, ILobSystemInstance si, object[] args, IExecutionContext context);

		// Token: 0x06020825 RID: 133157 RVA: 0x00B426F0 File Offset: 0x00B408F0
		protected virtual string DumpParameters(IMethod method, object[] parameterInstances)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("");
			IMethodInternal methodInternal = method as IMethodInternal;
			foreach (IParameter parameter in methodInternal.GetNonReturnParameters())
			{
				stringBuilder.Append("Parameter '");
				stringBuilder.Append(parameter.Name);
				stringBuilder.AppendLine("':");
				try
				{
					stringBuilder.Append(this.DumpParameter(parameter, parameterInstances[num]));
				}
				catch
				{
					stringBuilder.Append("... could not print value of Parameter '" + parameter.Name + "'\n");
				}
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020826 RID: 133158 RVA: 0x00B427C4 File Offset: 0x00B409C4
		protected virtual string DumpParameter(IParameter p, object instance)
		{
			object obj;
			if (p.GetProperties().TryGetValue("LogParameterValues", out obj) && Convert.ToBoolean(obj, CultureInfo.InvariantCulture))
			{
				StringBuilder stringBuilder = new StringBuilder();
				ITypeDescriptor rootTypeDescriptor = p.GetRootTypeDescriptor();
				ITypeReflector typeReflector = p.TypeReflector;
				this.DumpNode(rootTypeDescriptor, rootTypeDescriptor, instance, typeReflector, stringBuilder, "");
				return stringBuilder.ToString();
			}
			if (instance == null)
			{
				return "<null>";
			}
			return string.Format(CultureInfo.InvariantCulture, "An instance of type '{0}'.", new object[] { instance.GetType().AssemblyQualifiedName });
		}

		// Token: 0x06020827 RID: 133159 RVA: 0x00B42850 File Offset: 0x00B40A50
		private void DumpNode(ITypeDescriptor td, ITypeDescriptor instanceRoot, object instance, ITypeReflector tr, StringBuilder output, string padding)
		{
			if (!td.IsLeaf())
			{
				output.Append(padding);
				output.Append("TypeDesc ");
				output.Append(td.Name);
				output.AppendLine(": ");
				foreach (ITypeDescriptor typeDescriptor in td.GetChildTypeDescriptors())
				{
					this.DumpNode(typeDescriptor, td, tr.Get(td, instanceRoot, instance), tr, output, padding + "   ");
				}
				return;
			}
			output.Append(padding);
			output.Append("TypeDesc ");
			output.Append(td.Name);
			output.Append(": ");
			IFilterDescriptor filterDescriptor = null;
			if (td.IsFilterDescriptorSet)
			{
				filterDescriptor = td.GetFilterDescriptor();
			}
			object obj;
			if (filterDescriptor != null && filterDescriptor.FilterType.Equals(typeof(PasswordCredentialFilter)))
			{
				obj = "****";
			}
			else
			{
				obj = tr.Get(td, instanceRoot, instance);
			}
			if (obj != null)
			{
				output.AppendLine(obj.ToString());
				return;
			}
			output.AppendLine("null");
		}

		// Token: 0x06020828 RID: 133160 RVA: 0x00B42988 File Offset: 0x00B40B88
		protected virtual string DumpSignature(IMethod m)
		{
			StringBuilder stringBuilder = new StringBuilder();
			IMethodInternal methodInternal = m as IMethodInternal;
			foreach (IParameter parameter in methodInternal.GetNonReturnParameters())
			{
				stringBuilder.Append(parameter.GetRootTypeDescriptor().TypeName);
				stringBuilder.Append(" ");
				stringBuilder.Append(parameter.Name);
				stringBuilder.Append(", ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020829 RID: 133161
		internal abstract string GetLobServerName(ILobSystemInstance li);
	}
}
