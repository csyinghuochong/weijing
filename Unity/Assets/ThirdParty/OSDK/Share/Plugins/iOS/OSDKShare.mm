#import <Foundation/Foundation.h>
#import "OSDKiOSUtils.h"
#import <UnionOpenPlatformShare/UOPShareManager.h>
#import <UnionOpenPlatformShare/UOPShareDouyinContent.h>

typedef void(*OSDKShareCallback)(NSInteger errorCode, const char* errorMessage, NSInteger subErrorCode);
#if defined (__cplusplus)
extern "C" {
#endif

/*
 shareType: 1 = 分享视频到发布页，2 = 分享图片到发布页，3 = 分享图片到聊天页，4 = 分享图文混排到发布页，仅安卓支持
 mediaSource: 资源链接源，1 = 沙盒目录路径， 2 = 相册目录路径
 */
void OSDKShare(NSInteger shareType,
               NSInteger mediaSource,
               const char** mediaPathArray,
               NSInteger mediaPathArrayCount,
               const char** hashTags,
               NSInteger hashTagsCount,
               const char* state,
               BOOL shareToPublish,
               const char* title,
               const char* text,
               const char* extraJsonString,
               OSDKShareCallback shareCallback) {
    if (shareType == 4) {// 不支持的分享类型，报错在Unity端处理
        NSInteger errorCode = -5;
        NSString *errorMsgOC = @"iOS端不支持图文混排分享";
        const char* errorMsg = AutonomousStringCopy_initBridge(errorMsgOC.UTF8String);
        if (shareCallback) {
            shareCallback(errorCode, errorMsg, 0);
        }
        return;
    }
    NSArray *mediaPathArrayOC = [OSDKiOSUtils arrayWithCSharpCharArray:mediaPathArray arrayLength:mediaPathArrayCount];
    NSArray *hashTagsOC = [OSDKiOSUtils arrayWithCSharpCharArray:hashTags arrayLength:hashTagsCount];
    UOPShareDouyinContent *shareContent = nil;
    switch (shareType) {
        case 1: // 分享视频到发布页
        {
            UOPShareDouyinVideoContent *content = [[UOPShareDouyinVideoContent alloc] init];
            if (mediaSource == 1) {// 沙盒路径
                content.videoPath = mediaPathArrayOC.firstObject;
            } else {// 相册路径，04A17B71-790D-44CC-A76A-AFC119171E90/L0/001
                content.localIdentifiers = mediaPathArrayOC;
            }
            shareContent = content;
            shareContent.shareWay = UOPShareDouyinWayPublish;
        }
            break;
        case 2: case 3: {
            UOPShareDouyinImageContent *content = [[UOPShareDouyinImageContent alloc] init];
            NSString *imagePath = mediaPathArrayOC.firstObject;
            if (mediaSource == 1) {// 沙盒路径
                content.imagePath = imagePath;
            } else {// 相册路径，04A17B71-790D-44CC-A76A-AFC119171E90/L0/001
                content.localIdentifiers = mediaPathArrayOC;
            }
            shareContent = content;
            shareContent.shareWay = shareType == 2 ? UOPShareDouyinWayPublish : UOPShareDouyinWayIM;
        }
            break;
        default:
            break;
    }
    
    // 分享可选配置
    shareContent.hashtag = hashTagsOC.firstObject;
    shareContent.state = [OSDKiOSUtils stringWithUTF8String:state];
    shareContent.title = [OSDKiOSUtils stringWithUTF8String:title];
    shareContent.text = [OSDKiOSUtils stringWithUTF8String:text];
    NSString *extraJsonStringOC = [OSDKiOSUtils stringWithUTF8String:extraJsonString];
    shareContent.extraInfo = [OSDKiOSUtils dictionaryWithJSONString:extraJsonStringOC];
    // 分享
    [[UOPShareManager sharedManager] shareContent:shareContent completion:^(UOPShareResponse * _Nonnull response) {
        NSInteger errorCode = response.code;
        NSString *errorMsgOC = response.error.localizedDescription;
        const char* errorMsg = AutonomousStringCopy_initBridge(errorMsgOC.UTF8String);
        if (shareCallback) {
            shareCallback(errorCode, errorMsg, 0);
        }
    }];
}
    
#if defined (__cplusplus)
}
#endif
