using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003722 RID: 14114
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class StreamableField : IStreamableField, IDisposable
	{
		// Token: 0x06020A86 RID: 133766 RVA: 0x00B57A10 File Offset: 0x00B55C10
		internal StreamableField(IMethodInstance streamAccessor, IEntityInstance instance)
		{
			if (streamAccessor == null)
			{
				throw new ArgumentNullException("streamAccessor");
			}
			if (streamAccessor.MethodInstanceType != MethodInstanceType.StreamAccessor)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_WrongStereotype"), new object[] { streamAccessor.MethodInstanceType.ToString() }), "streamAccessor");
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.streamAccessor = streamAccessor;
			this.instance = instance;
		}

		// Token: 0x06020A87 RID: 133767 RVA: 0x00B57A98 File Offset: 0x00B55C98
		~StreamableField()
		{
			this.Dispose(false);
		}

		// Token: 0x06020A88 RID: 133768 RVA: 0x00B57AC8 File Offset: 0x00B55CC8
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020A89 RID: 133769 RVA: 0x00B57AD8 File Offset: 0x00B55CD8
		public Stream GetData()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (this.adapterObject == null)
			{
				this.adapterObject = this.ExecuteStreamAccessor();
				this.returnedStream = this.adapterObject.GetStream();
				return this.returnedStream;
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_Reuse"));
		}

		// Token: 0x1700A65B RID: 42587
		// (get) Token: 0x06020A8A RID: 133770 RVA: 0x00B57B3E File Offset: 0x00B55D3E
		public string StreamAccessorName
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return this.streamAccessor.Name;
			}
		}

		// Token: 0x1700A65C RID: 42588
		// (get) Token: 0x06020A8B RID: 133771 RVA: 0x00B57B64 File Offset: 0x00B55D64
		public IInstance ParentInstance
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return this.instance;
			}
		}

		// Token: 0x06020A8C RID: 133772 RVA: 0x00B57B85 File Offset: 0x00B55D85
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed && disposing)
			{
				if (this.adapterObject != null)
				{
					this.adapterObject.Dispose();
				}
				if (this.returnedStream != null)
				{
					this.returnedStream.Dispose();
				}
			}
			this.disposed = true;
		}

		// Token: 0x06020A8D RID: 133773 RVA: 0x00B57BC0 File Offset: 0x00B55DC0
		private IStreamingAdapterObject ExecuteStreamAccessor()
		{
			ILobSystem lobSystem = this.instance.LobSystemInstance.GetLobSystem();
			IMethod method = this.streamAccessor.GetMethod();
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(this.streamAccessor, nonReturnParameters);
			Identity identity = this.instance.GetIdentity();
			object[] identifierValues = identity.GetIdentifierValues();
			if (identifierValues.Length == 0)
			{
				IEntity entity = method.GetDataClass() as IEntity;
				if (entity != null && entity.GetIdentifierCount() == 0)
				{
					throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs8"), typeof(IEntity), ExceptionHelper.Instance);
				}
			}
			IdentifierProvider identifierProvider = new IdentifierProvider(array, nonReturnParameters);
			CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
			primaryIdentifier.SetIdentity(identity);
			object obj = DataClassRuntime.Instance.ExecuteInternal(this.instance.Entity, this.instance.LobSystemInstance, lobSystem, this.streamAccessor, method, nonReturnParameters, ref array);
			IStreamingAdapterObject streamingAdapterObject = obj as IStreamingAdapterObject;
			Stream stream = ((streamingAdapterObject == null) ? (obj as Stream) : null);
			if (streamingAdapterObject != null)
			{
				return streamingAdapterObject;
			}
			if (stream != null)
			{
				return new StreamableField.StreamWrapper(stream);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_NoStreamingObject"), new object[] { this.streamAccessor.Name }));
		}

		// Token: 0x0401AA06 RID: 109062
		private bool disposed;

		// Token: 0x0401AA07 RID: 109063
		private IMethodInstance streamAccessor;

		// Token: 0x0401AA08 RID: 109064
		private IStreamingAdapterObject adapterObject;

		// Token: 0x0401AA09 RID: 109065
		private Stream returnedStream;

		// Token: 0x0401AA0A RID: 109066
		private IEntityInstance instance;

		// Token: 0x02003723 RID: 14115
		private class StreamWrapper : IStreamingAdapterObject, IDisposable
		{
			// Token: 0x06020A8E RID: 133774 RVA: 0x00B57D0D File Offset: 0x00B55F0D
			internal StreamWrapper(Stream stream)
			{
				this.wrappedStream = stream;
			}

			// Token: 0x06020A8F RID: 133775 RVA: 0x00B57D1C File Offset: 0x00B55F1C
			public Stream GetStream()
			{
				return this.wrappedStream;
			}

			// Token: 0x06020A90 RID: 133776 RVA: 0x00B57D24 File Offset: 0x00B55F24
			public void Dispose()
			{
				this.wrappedStream.Dispose();
			}

			// Token: 0x0401AA0B RID: 109067
			private Stream wrappedStream;
		}
	}
}
