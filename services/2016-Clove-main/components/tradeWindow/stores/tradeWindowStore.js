import { useState } from "react";
import { createContainer } from "unstated-next";

const TradeWindowStore = createContainer(() => {
  const [partnerUserId, setPartnerUserId] = useState(null);
  const [offerItems, setOfferItems] = useState([]);
  const [requestItems, setRequestItems] = useState([]);
  const [offerCrolve, setOfferCrolve] = useState(null);
  const [requestCrolve, setRequestCrolve] = useState(null);
  const [feedback, setFeedback] = useState(null);
  const [counterId, setCounterId] = useState(null);

  return {
    counterId,
    setCounterId,

    offerItems,
    setOfferItems,

    requestItems,
    setRequestItems,

    offerCrolve,
    setOfferCrolve,

    requestCrolve,
    setRequestCrolve,

    partnerUserId,
    setPartnerUserId,

    feedback,
    setFeedback,
  }
});

export default TradeWindowStore;