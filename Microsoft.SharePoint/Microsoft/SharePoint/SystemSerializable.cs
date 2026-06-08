using System;
using System.Runtime.Serialization;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001150 RID: 4432
	[Serializable]
	internal class SystemSerializable<TCobaltObject> : ISerializable where TCobaltObject : ICobaltSerializable
	{
		// Token: 0x0600B1C1 RID: 45505 RVA: 0x0047B575 File Offset: 0x00479775
		public SystemSerializable(TCobaltObject cobaltObject)
		{
			this._cobaltObject = cobaltObject;
		}

		// Token: 0x0600B1C2 RID: 45506 RVA: 0x0047B584 File Offset: 0x00479784
		public SystemSerializable(SerializationInfo serializationInfo, StreamingContext context)
		{
			Atom atom = (Atom)serializationInfo.GetValue("CobaltSerializable", typeof(Atom));
			this._cobaltObject = CobaltSerializable.Deserialize<TCobaltObject>(atom, null);
		}

		// Token: 0x17003556 RID: 13654
		// (get) Token: 0x0600B1C3 RID: 45507 RVA: 0x0047B5BF File Offset: 0x004797BF
		public TCobaltObject CobaltObject
		{
			get
			{
				return this._cobaltObject;
			}
		}

		// Token: 0x0600B1C4 RID: 45508 RVA: 0x0047B5C7 File Offset: 0x004797C7
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("CobaltSerializable", CobaltSerializable.Serialize(this._cobaltObject, null, 1));
		}

		// Token: 0x040065BC RID: 26044
		private const string ValueName = "CobaltSerializable";

		// Token: 0x040065BD RID: 26045
		private readonly TCobaltObject _cobaltObject;
	}
}
