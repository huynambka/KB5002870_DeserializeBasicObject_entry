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

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class StreamableField : IStreamableField, IDisposable
{
	private class StreamWrapper : IStreamingAdapterObject, IDisposable
	{
		private Stream wrappedStream;

		internal StreamWrapper(Stream stream)
		{
			wrappedStream = stream;
		}

		public Stream GetStream()
		{
			return wrappedStream;
		}

		public void Dispose()
		{
			wrappedStream.Dispose();
		}
	}

	private bool disposed;

	private IMethodInstance streamAccessor;

	private IStreamingAdapterObject adapterObject;

	private Stream returnedStream;

	private IEntityInstance instance;

	public string StreamAccessorName
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return ((IMetadataStruct)streamAccessor).Name;
		}
	}

	public IInstance ParentInstance
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			return (IInstance)(object)instance;
		}
	}

	internal StreamableField(IMethodInstance streamAccessor, IEntityInstance instance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (streamAccessor == null)
		{
			throw new ArgumentNullException("streamAccessor");
		}
		if ((int)streamAccessor.MethodInstanceType != 16)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_WrongStereotype"), new object[1] { ((object)streamAccessor.MethodInstanceType).ToString() }), "streamAccessor");
		}
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		this.streamAccessor = streamAccessor;
		this.instance = instance;
	}

	~StreamableField()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public Stream GetData()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		if (adapterObject == null)
		{
			adapterObject = ExecuteStreamAccessor();
			returnedStream = adapterObject.GetStream();
			return returnedStream;
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_Reuse"));
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed && disposing)
		{
			if (adapterObject != null)
			{
				((IDisposable)adapterObject).Dispose();
			}
			if (returnedStream != null)
			{
				returnedStream.Dispose();
			}
		}
		disposed = true;
	}

	private IStreamingAdapterObject ExecuteStreamAccessor()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		ILobSystem lobSystem = instance.LobSystemInstance.GetLobSystem();
		IMethod method = streamAccessor.GetMethod();
		IMethodInternal methodInternal = method as IMethodInternal;
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(streamAccessor, nonReturnParameters);
		Identity identity = instance.GetIdentity();
		object[] identifierValues = identity.GetIdentifierValues();
		if (identifierValues.Length == 0)
		{
			IDataClass dataClass = method.GetDataClass();
			IEntity val = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
			if (val != null && val.GetIdentifierCount() == 0)
			{
				throw new MetadataException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs8"), typeof(IEntity), ExceptionHelper.Instance);
			}
		}
		IdentifierProvider identifierProvider = new IdentifierProvider(overrideArgs, nonReturnParameters);
		CompositeIdentifier primaryIdentifier = identifierProvider.GetPrimaryIdentifier();
		primaryIdentifier.SetIdentity(identity);
		object obj = DataClassRuntime.Instance.ExecuteInternal((IDataClass)(object)instance.Entity, instance.LobSystemInstance, lobSystem, streamAccessor, method, nonReturnParameters, ref overrideArgs);
		IStreamingAdapterObject val2 = (IStreamingAdapterObject)((obj is IStreamingAdapterObject) ? obj : null);
		Stream stream = ((val2 == null) ? (obj as Stream) : null);
		if (val2 != null)
		{
			return val2;
		}
		if (stream != null)
		{
			return (IStreamingAdapterObject)(object)new StreamWrapper(stream);
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_StreamableField_NoStreamingObject"), new object[1] { ((IMetadataStruct)streamAccessor).Name }));
	}
}
