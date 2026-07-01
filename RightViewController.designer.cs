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
	[Register ("RightViewController")]
	partial class RightViewController
	{
		[Outlet]
		AppKit.NSProgressIndicator AsyncProgress { get; set; }

		[Outlet]
		AppKit.NSProgressIndicator IndeterminatePI { get; set; }

		[Outlet]
		AppKit.NSLevelIndicatorCell LevelIndicator { get; set; }

		[Outlet]
		AppKit.NSProgressIndicator ProgressIndicator { get; set; }

		[Action ("SegmentButtonPressed:")]
		partial void SegmentButtonPressed (Foundation.NSObject sender);

		void ReleaseDesignerOutlets ()
		{
			if (AsyncProgress != null) {
				AsyncProgress.Dispose ();
				AsyncProgress = null;
			}

			if (IndeterminatePI != null) {
				IndeterminatePI.Dispose ();
				IndeterminatePI = null;
			}

			if (LevelIndicator != null) {
				LevelIndicator.Dispose ();
				LevelIndicator = null;
			}

			if (ProgressIndicator != null) {
				ProgressIndicator.Dispose ();
				ProgressIndicator = null;
			}

		}
	}
}
