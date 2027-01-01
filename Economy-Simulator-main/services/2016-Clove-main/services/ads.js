import request, { getBaseUrl, getFullUrl } from "../lib/request"

export const uploadAdvertisement = ({ file, name, targetId, type }) => {
  let formData = new FormData();
  formData.append('name', name);
  formData.append('files', file);
  return request('POST', getFullUrl('ads', '/v1/user-ads/'+type+'/create?assetId=' + targetId), formData);
}


// Note: Endpoint is temporary until Clove actually adds a "get ads" endpoint
export const getAds = ({ creatorId, creatorType }) => {
  return request('GET', getFullUrl('ads', '/v1/user-ads/'+(creatorType === 'User' ? 'User' : 'Group')+'/' + creatorId)).then(d => d.data);
}

// Note: Endpoint is temporary until Clove adds an ads.Clove.com "buy ads" endpoint
export const bidOnAd = ({ adId, Crolve }) => {
  return request('POST', getFullUrl('ads', '/v1/user-ads/' + adId + '/run'), {
    Crolve,
  })
}