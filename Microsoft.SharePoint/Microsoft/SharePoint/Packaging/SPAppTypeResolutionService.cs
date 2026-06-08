using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D8F RID: 7567
	internal class SPAppTypeResolutionService : ITypeResolutionService
	{
		// Token: 0x06012AF7 RID: 76535 RVA: 0x007275CC File Offset: 0x007257CC
		public SPAppTypeResolutionService()
		{
			this.comparisonComparer = Type.GetType("System.Collections.Generic.ComparisonComparer`1[[System.String]]");
		}

		// Token: 0x06012AF8 RID: 76536 RVA: 0x007275E4 File Offset: 0x007257E4
		public Assembly GetAssembly(AssemblyName name)
		{
			SPAppTypeResolutionService.ThrowNYIException();
			return null;
		}

		// Token: 0x06012AF9 RID: 76537 RVA: 0x007275EC File Offset: 0x007257EC
		public Assembly GetAssembly(AssemblyName name, bool throwOnError)
		{
			SPAppTypeResolutionService.ThrowNYIException();
			return null;
		}

		// Token: 0x06012AFA RID: 76538 RVA: 0x007275F4 File Offset: 0x007257F4
		private static void ThrowNYIException()
		{
			ULS.SendTraceTag(35727107U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Method not implemented, this should never be hit.");
			throw new NotImplementedException();
		}

		// Token: 0x06012AFB RID: 76539 RVA: 0x00727611 File Offset: 0x00725811
		public string GetPathOfAssembly(AssemblyName name)
		{
			SPAppTypeResolutionService.ThrowNYIException();
			return null;
		}

		// Token: 0x06012AFC RID: 76540 RVA: 0x00727619 File Offset: 0x00725819
		public Type GetType(string name)
		{
			return this.GetType(name, true);
		}

		// Token: 0x06012AFD RID: 76541 RVA: 0x00727624 File Offset: 0x00725824
		public Type GetType(string name, bool throwOnError)
		{
			if (string.IsNullOrEmpty(name))
			{
				if (throwOnError)
				{
					throw new TypeLoadException("name is null");
				}
				return null;
			}
			else
			{
				Type typeFromHandle = typeof(string);
				if (name == typeFromHandle.AssemblyQualifiedName)
				{
					return typeFromHandle;
				}
				Type typeFromHandle2 = typeof(SortedSet<string>);
				if (name == typeFromHandle2.AssemblyQualifiedName)
				{
					return typeFromHandle2;
				}
				if (this.comparisonComparer != null && this.comparisonComparer.AssemblyQualifiedName == name)
				{
					return this.comparisonComparer;
				}
				if (throwOnError)
				{
					throw new TypeLoadException(string.Format("Assembly of type {0} not supported", name));
				}
				return null;
			}
		}

		// Token: 0x06012AFE RID: 76542 RVA: 0x007276BC File Offset: 0x007258BC
		public Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			SPAppTypeResolutionService.ThrowNYIException();
			return null;
		}

		// Token: 0x06012AFF RID: 76543 RVA: 0x007276C4 File Offset: 0x007258C4
		public void ReferenceAssembly(AssemblyName name)
		{
			SPAppTypeResolutionService.ThrowNYIException();
		}

		// Token: 0x0400C537 RID: 50487
		private Type comparisonComparer;
	}
}
