//
//  UOPShareResponse.h
//  UnionOpenPlatform
//
//  Created by ByteDance on 2021/6/10.
//

#import <Foundation/Foundation.h>
#import <UnionOpenPlatformShare/UOPServiceShareProtocol.h>

NS_ASSUME_NONNULL_BEGIN

@interface UOPShareResponse : NSObject<UOPServiceShareResponseProtocol>

@property (nonatomic, assign) UOPShareErrorCode code;

@property (nonatomic, strong) NSError *error;

@end

NS_ASSUME_NONNULL_END
