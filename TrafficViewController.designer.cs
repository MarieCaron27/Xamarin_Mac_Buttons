// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace boutons
{
	[Register ("TrafficViewController")]
	partial class TrafficViewController
	{
		[Outlet]
		AppKit.NSButton BtnSelectedCar { get; set; }

		[Outlet]
		AppKit.NSButton CheckBoxAdjustTimeTraffic { get; set; }

		[Outlet]
		AppKit.NSTextField FeedBackLabel { get; set; }

		[Outlet]
		AppKit.NSTextField TransportTypeTxtField { get; set; }

		[Action ("BtnRadioPT:")]
		partial void BtnRadioPT (Foundation.NSObject sender);

		void ReleaseDesignerOutlets ()
		{
			if (BtnSelectedCar != null) {
				BtnSelectedCar.Dispose ();
				BtnSelectedCar = null;
			}

			if (CheckBoxAdjustTimeTraffic != null) {
				CheckBoxAdjustTimeTraffic.Dispose ();
				CheckBoxAdjustTimeTraffic = null;
			}

			if (TransportTypeTxtField != null) {
				TransportTypeTxtField.Dispose ();
				TransportTypeTxtField = null;
			}

			if (FeedBackLabel != null) {
				FeedBackLabel.Dispose ();
				FeedBackLabel = null;
			}

		}
	}
}
