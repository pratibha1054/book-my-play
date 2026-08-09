CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `about_settings` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `Title` longtext CHARACTER SET utf8mb4 NULL,
    `Description` varchar(3000) CHARACTER SET utf8mb4 NULL,
    `Mission` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `Vision` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `CompanyValues` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `ImageUrl` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_about_settings` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `categories` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CategoryName` longtext CHARACTER SET utf8mb4 NULL,
    `Description` longtext CHARACTER SET utf8mb4 NULL,
    `Icon` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_categories` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `contact_settings` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CompanyName` longtext CHARACTER SET utf8mb4 NULL,
    `Phone` longtext CHARACTER SET utf8mb4 NULL,
    `Email` longtext CHARACTER SET utf8mb4 NULL,
    `OfficeAddress` longtext CHARACTER SET utf8mb4 NULL,
    `GoogleMapsLocation` longtext CHARACTER SET utf8mb4 NULL,
    `FacebookUrl` longtext CHARACTER SET utf8mb4 NULL,
    `InstagramUrl` longtext CHARACTER SET utf8mb4 NULL,
    `TwitterUrl` longtext CHARACTER SET utf8mb4 NULL,
    `LinkedinUrl` longtext CHARACTER SET utf8mb4 NULL,
    `WhatsAppNumber` longtext CHARACTER SET utf8mb4 NULL,
    `SupportEmail` longtext CHARACTER SET utf8mb4 NULL,
    `BusinessHours` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_contact_settings` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `coupons` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CouponCode` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Discount` decimal(18,2) NULL,
    `ExpiryDate` date NULL,
    `UsageLimit` int NULL,
    `UsageCount` int NOT NULL,
    `Status` longtext CHARACTER SET utf8mb4 NULL,
    `Title` longtext CHARACTER SET utf8mb4 NULL,
    `Description` longtext CHARACTER SET utf8mb4 NULL,
    `MinOrderAmount` decimal(18,2) NULL,
    `ValidFrom` date NULL,
    `TermsAndConditions` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_coupons` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `notifications` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `Title` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Message` varchar(1000) CHARACTER SET utf8mb4 NOT NULL,
    `Type` longtext CHARACTER SET utf8mb4 NULL,
    `Status` longtext CHARACTER SET utf8mb4 NOT NULL DEFAULT ('UNREAD'),
    `created_at` datetime(6) NOT NULL,
    `read_at` datetime(6) NULL,
    CONSTRAINT `PK_notifications` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `payments` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `PaymentId` longtext CHARACTER SET utf8mb4 NULL,
    `booking_id` bigint NOT NULL,
    `Amount` decimal(18,2) NOT NULL,
    `PaymentMethod` longtext CHARACTER SET utf8mb4 NULL,
    `PaymentStatus` longtext CHARACTER SET utf8mb4 NOT NULL,
    `TransactionId` longtext CHARACTER SET utf8mb4 NULL,
    `payment_date` datetime(6) NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_payments` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `slots` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `VenueId` bigint NULL,
    `SlotDate` date NULL,
    `StartTime` time(6) NULL,
    `EndTime` time(6) NULL,
    `IsBooked` tinyint(1) NOT NULL,
    CONSTRAINT `PK_slots` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `sport_category_requests` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `sport_name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Description` longtext CHARACTER SET utf8mb4 NULL,
    `requested_by_vendor_id` bigint NOT NULL,
    `Status` longtext CHARACTER SET utf8mb4 NOT NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_sport_category_requests` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `subscription_plans` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `PlanName` longtext CHARACTER SET utf8mb4 NULL,
    `Duration` int NULL,
    `Price` decimal(18,2) NULL,
    `Description` longtext CHARACTER SET utf8mb4 NULL,
    `Status` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_subscription_plans` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `users` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `FullName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Email` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Password` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Phone` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Role` longtext CHARACTER SET utf8mb4 NOT NULL,
    `profile_image` longtext CHARACTER SET utf8mb4 NULL,
    `Address` longtext CHARACTER SET utf8mb4 NULL,
    `City` longtext CHARACTER SET utf8mb4 NULL,
    `BusinessName` longtext CHARACTER SET utf8mb4 NULL,
    `IsBlocked` tinyint(1) NOT NULL,
    CONSTRAINT `PK_users` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `vendor_subscriptions` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `VendorId` bigint NULL,
    `PlanId` bigint NULL,
    `Amount` decimal(18,2) NULL,
    `PaymentDate` datetime(6) NULL,
    `ExpiryDate` date NULL,
    `PaymentStatus` longtext CHARACTER SET utf8mb4 NULL,
    `TransactionId` longtext CHARACTER SET utf8mb4 NULL,
    `PlanName` longtext CHARACTER SET utf8mb4 NULL,
    `Status` longtext CHARACTER SET utf8mb4 NULL,
    `PlanType` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_vendor_subscriptions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `venues` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `VendorId` bigint NULL,
    `VenueName` longtext CHARACTER SET utf8mb4 NOT NULL,
    `category_id` bigint NOT NULL,
    `City` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Address` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `PricePerHour` decimal(18,2) NULL,
    `ImageUrl` longtext CHARACTER SET utf8mb4 NULL,
    `Latitude` double NULL,
    `Longitude` double NULL,
    `State` longtext CHARACTER SET utf8mb4 NULL,
    `Country` longtext CHARACTER SET utf8mb4 NULL,
    `PostalCode` longtext CHARACTER SET utf8mb4 NULL,
    `OpenTime` longtext CHARACTER SET utf8mb4 NULL,
    `CloseTime` longtext CHARACTER SET utf8mb4 NULL,
    `SlotDuration` int NULL,
    `Status` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Tag` longtext CHARACTER SET utf8mb4 NOT NULL,
    `AverageRating` double NOT NULL DEFAULT 0.0,
    `TotalReviews` int NOT NULL DEFAULT 0,
    CONSTRAINT `PK_venues` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_venues_categories_category_id` FOREIGN KEY (`category_id`) REFERENCES `categories` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `bookings` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NOT NULL,
    `venue_id` bigint NOT NULL,
    `BookingDate` date NULL,
    `StartTime` time(6) NULL,
    `EndTime` time(6) NULL,
    `TotalPrice` decimal(18,2) NULL,
    `OriginalAmount` decimal(18,2) NULL,
    `DiscountAmount` decimal(18,2) NULL,
    `CouponCode` longtext CHARACTER SET utf8mb4 NULL,
    `FinalAmountPaid` decimal(18,2) NULL,
    `BookingStatus` longtext CHARACTER SET utf8mb4 NOT NULL,
    `created_at` datetime(6) NOT NULL,
    `slot_id` bigint NULL,
    CONSTRAINT `PK_bookings` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_bookings_slots_slot_id` FOREIGN KEY (`slot_id`) REFERENCES `slots` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_bookings_users_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_bookings_venues_venue_id` FOREIGN KEY (`venue_id`) REFERENCES `venues` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `reviews` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `user_id` bigint NULL,
    `Rating` int NULL,
    `Title` longtext CHARACTER SET utf8mb4 NULL,
    `booking_id` bigint NULL,
    `Comment` varchar(1000) CHARACTER SET utf8mb4 NULL,
    `VendorReply` longtext CHARACTER SET utf8mb4 NULL,
    `reply_at` datetime(6) NULL,
    `IsHidden` tinyint(1) NOT NULL,
    `venue_id` bigint NOT NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_reviews` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_reviews_venues_venue_id` FOREIGN KEY (`venue_id`) REFERENCES `venues` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `venue_images` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `venue_id` bigint NOT NULL,
    `ImagePath` longtext CHARACTER SET utf8mb4 NOT NULL,
    `IsCover` tinyint(1) NOT NULL,
    CONSTRAINT `PK_venue_images` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_venue_images_venues_venue_id` FOREIGN KEY (`venue_id`) REFERENCES `venues` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_bookings_slot_id` ON `bookings` (`slot_id`);

CREATE INDEX `IX_bookings_user_id` ON `bookings` (`user_id`);

CREATE INDEX `IX_bookings_venue_id` ON `bookings` (`venue_id`);

CREATE UNIQUE INDEX `IX_coupons_CouponCode` ON `coupons` (`CouponCode`);

CREATE INDEX `IX_reviews_venue_id` ON `reviews` (`venue_id`);

CREATE UNIQUE INDEX `IX_users_Email` ON `users` (`Email`);

CREATE INDEX `IX_venue_images_venue_id` ON `venue_images` (`venue_id`);

CREATE INDEX `IX_venues_category_id` ON `venues` (`category_id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260803135720_InitialCreate', '8.0.29');

COMMIT;

