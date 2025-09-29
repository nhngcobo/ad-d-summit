import React from 'react';
import { Platform, Text, View } from 'react-native';

let NativeMapView: any = null;
if (Platform.OS !== 'web') {
  try {
    NativeMapView = require('react-native-maps').default;
  } catch (e) {
    NativeMapView = null;
  }
}

let WebMapView: any = null;
if (Platform.OS === 'web') {
  try {
    WebMapView = require('./WebMapView').default;
  } catch (e) {
    WebMapView = null;
  }
}

const CrossPlatformMap = (props: any) => {
  if (Platform.OS === 'web') {
    if (WebMapView) {
      return <WebMapView {...props} />;
    }
    return (
      <View style={{ flex: 1, justifyContent: 'center', alignItems: 'center' }}>
        <Text>Map is not available on web. Please install react-leaflet and leaflet.</Text>
      </View>
    );
  } else {
    if (NativeMapView) {
      return <NativeMapView {...props} />;
    }
    return (
      <View style={{ flex: 1, justifyContent: 'center', alignItems: 'center' }}>
        <Text>Map is not available on this platform.</Text>
      </View>
    );
  }
};

export default CrossPlatformMap;
