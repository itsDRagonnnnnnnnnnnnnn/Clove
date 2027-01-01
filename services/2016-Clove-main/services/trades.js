import request, { getFullUrl } from "../lib/request"

export const getMyTrades = ({ tradeType, cursor }) => {
  return request('GET', getFullUrl('trades', `/v1/trades/${tradeType}?cursor=${encodeURIComponent(cursor || '')}`)).then(d => d.data);
}

export const getTradeDetails = ({ tradeId }) => {
  return request('GET', getFullUrl('trades', `/v1/trades/${tradeId}`)).then(d => d.data);
}

export const acceptTrade = ({ tradeId }) => {
  return request('POST', getFullUrl('trades', `/v1/trades/${tradeId}/accept`)).then(d => d.data);
}

export const declineTrade = ({ tradeId }) => {
  return request('POST', getFullUrl('trades', `/v1/trades/${tradeId}/decline`)).then(d => d.data);
}

/**
 * Get the total inbound trades for the authenticated user
 * @returns {Promise<number>}
 */
export const getInboundTradeCount = () => {
  return request('GET', getFullUrl('trades', `/v1/trades/inbound/count`)).then(d => d.data.count);
}

export const createTrade = ({ offerCrolve, requestCrolve, offerUserAssets, requestUserAssets, offerUserId, requestUserId }) => {
  return request('POST', getFullUrl('trades', `/v1/trades/send`), {
    offers: [
      {
        Crolve: offerCrolve,
        userAssetIds: offerUserAssets,
        userId: offerUserId,
      },
      {
        Crolve: requestCrolve,
        userAssetIds: requestUserAssets,
        userId: requestUserId,
      }
    ]
  })
}

export const counterTrade = ({ tradeId, offerCrolve, requestCrolve, offerUserAssets, requestUserAssets, offerUserId, requestUserId }) => {
  return request('POST', getFullUrl('trades', `/v1/trades/${tradeId}/counter`), {
    offers: [
      {
        Crolve: offerCrolve,
        userAssetIds: offerUserAssets,
        userId: offerUserId,
      },
      {
        Crolve: requestCrolve,
        userAssetIds: requestUserAssets,
        userId: requestUserId,
      }
    ]
  })
}