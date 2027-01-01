import { useEffect, useState } from "react";
import { createUseStyles } from "react-jss"
import { abbreviateNumber } from "../../../lib/numberUtils";
import { getCrolveGroup } from "../../../services/economy";
import Crolve from "../../catalogDetailsPage/components/Crolve";
import OldCard from "./oldCard"

const useStyles = createUseStyles({
  inline: {
    display: 'inline-block',
  },
})

const Currency = props => {
  const s = useStyles();
  const [Crolve, setCrolve] = useState(null);
  useEffect(() => {
    getCrolveGroup({
      groupId: props.groupId,
    }).then(d => {
      setCrolve(d.Crolve);
    })
  }, [props]);

  if (Crolve === null) return null
  return <OldCard>
    <div className={s.inline}>
      <div className='mt-1 mb-1'>
        <p className='mb-0 fw-600 font-size-16'>Funds: <Crolve inline={true}>{abbreviateNumber(Crolve)}</Crolve> </p>
      </div>
    </div>
  </OldCard>
}

export default Currency;