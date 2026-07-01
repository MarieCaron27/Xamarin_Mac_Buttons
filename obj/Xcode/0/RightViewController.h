// WARNING
// This file has been generated automatically by Rider IDE to
// mirror C# types. Changes in this file made by drag-connecting
// from the UI designer will be synchronized back to C#, but
// more complex manual changes may not transfer correctly.


#import <Foundation/Foundation.h>
#import <AppKit/AppKit.h>


@interface RightViewController : NSViewController {
	NSProgressIndicator *_AsyncProgress;
	NSProgressIndicator *_IndeterminatePI;
	NSLevelIndicatorCell *_LevelIndicator;
	NSProgressIndicator *_ProgressIndicator;
}

@property (nonatomic, retain) IBOutlet NSProgressIndicator *AsyncProgress;

@property (nonatomic, retain) IBOutlet NSProgressIndicator *IndeterminatePI;

@property (nonatomic, retain) IBOutlet NSLevelIndicatorCell *LevelIndicator;

@property (nonatomic, retain) IBOutlet NSProgressIndicator *ProgressIndicator;

- (IBAction)SegmentButtonPressed:(id)sender;

@end
