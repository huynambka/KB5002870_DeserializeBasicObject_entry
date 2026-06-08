using System;
using Cobalt;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001109 RID: 4361
	internal class OurRequestManipulator : RequestManipulator
	{
		// Token: 0x0600AFA5 RID: 44965 RVA: 0x0046B0AE File Offset: 0x004692AE
		public OurRequestManipulator(RequestProcessor next, SPFile file)
			: base(next, true)
		{
			this._file = file;
		}

		// Token: 0x0600AFA6 RID: 44966 RVA: 0x0046B0C0 File Offset: 0x004692C0
		public override void OnBeforeExecuteRequest(Request request)
		{
			base.OnBeforeExecuteRequest(request);
			if (request.FailOnFileNotFound && this._file.Exists)
			{
				if (this._isBitsStub == null)
				{
					this._isBitsStub = new bool?(this._file.Properties.ContainsKey("vti_bitsstubfile"));
				}
				if (this._isBitsStub.Value)
				{
					throw new ErrorException(new Error(ErrorValue.FileNotFound, 0U), 0U);
				}
			}
		}

		// Token: 0x04006497 RID: 25751
		private bool? _isBitsStub;

		// Token: 0x04006498 RID: 25752
		private readonly SPFile _file;
	}
}
