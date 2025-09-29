import React from 'react';
// @ts-ignore
import 'leaflet/dist/leaflet.css';
import { MapContainer, Marker, Popup, TileLayer } from 'react-leaflet';

// Default center and zoom for demonstration
const DEFAULT_CENTER = [51.505, -0.09];
const DEFAULT_ZOOM = 13;

const WebMapView = ({ center = DEFAULT_CENTER, zoom = DEFAULT_ZOOM, markers = [], style = { height: '100%', width: '100%' } }: any) => {
  if (typeof window === 'undefined') {
    return null;
  }
  return (
    <div style={style}>
      {/* @ts-ignore */}
      <MapContainer center={center} zoom={zoom} style={{ height: '100%', width: '100%' }}>
        {/* @ts-ignore */}
        <TileLayer
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          // @ts-ignore
          attribution="&copy; <a href='https://osm.org/copyright'>OpenStreetMap</a> contributors"
        />
        {markers.map((marker: any, idx: number) => (
          <Marker key={idx} position={marker.position || marker.coordinate}>
            {marker.popup || marker.title ? <Popup>{marker.popup || marker.title}</Popup> : null}
          </Marker>
        ))}
      </MapContainer>
    </div>
  );
};

export default WebMapView;
